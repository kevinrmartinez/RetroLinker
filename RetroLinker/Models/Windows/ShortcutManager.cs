/*
    RetroLinker: A .NET GUI application to help create desktop links of games running on RetroArch.
    Copyright (C) 2023-2026 Kevin Rafael Martinez Johnston

    This program is free software: you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/

using System.Diagnostics;
using RetroLinker.Models.DesktopLink;
using RetroLinker.Models.IO;
using RetroLinker.Models.Settings;
using SharpShellLink;

namespace RetroLinker.Models.Windows;

[SupportedOSPlatform(App.PlatformWin)]
public static class ShortcutManager
{
    public static async Task CreateShortcut(OsLinkParameters linkBase)
    {
        var link = (WindowsLinkParameters)linkBase;
        const int iconIndex = 0;    // This may be changeable in the future
        var outputFile = Shortcut.CreateShortcut(link.RaExecutable, link.RaArguments, link.IconPath, iconIndex);
        outputFile.StringData?.WorkingDir = link.RaWorkDir ?? string.Empty;
        outputFile.StringData?.NameString = link.Description ?? string.Empty;
        if (link.RaExecutable.Contains("powershell", StringComparison.OrdinalIgnoreCase) &&
            !link.RaArguments.Contains("-v"))   // I think is kind of useless
            outputFile.ShowCommand = SharpShellLink.Flags.ShowCommand.SW_SHOWMINNOACTIVE;

        await FileOps.WriteAllBytesToFileAsync(link.OutputPath, outputFile.GetBytes());
        Logger.Info($"\"{link.OutputPath}\" file created successfully.");
    }

    public static async Task<OsLinkParameters> ReadShortcut(string linkPath) {
        var inputBytes = await FileOps.ReadFileBytesToEndAsync(linkPath);
        var shortcut = Shortcut.FromByteArray(inputBytes);
        return new WindowsLinkParameters(shortcut, linkPath);
    }

    public static async Task CreateTileIcoShortcut(OsLinkParameters linkBase)
    {
        var link = (WindowsLinkParameters)linkBase;
        var args = CommandLine.ManagerTileico.GetArgsForCreateCustom(link);
        if (args.Length == 0) throw new CommandLineParserException("Could not build arguments for Tileico Shortcut");
        // Execute Tileico
        await ExecuteTileIco(args);
    }

    private static async Task ExecuteTileIco(string[] args)
    {
        var tileIcoPath = SettingsOps.GetCachedSettings().TileIcoPath;
        ArgumentException.ThrowIfNullOrWhiteSpace(tileIcoPath);
        var psi = new ProcessStartInfo(tileIcoPath)
        {
            UseShellExecute = false,
            RedirectStandardError = true,
#if DEBUG
            CreateNoWindow = false,
#else
            CreateNoWindow = true,
#endif
        };
        foreach (var argument in args) {
            psi.ArgumentList.Add(argument);
        }
        using var proc = Process.Start(psi);

        if (proc is null) throw new ApplicationException($"'{psi.FileName}' failed to start");
        // var errorsTask = proc.StandardError.ReadToEndAsync();
        await proc.WaitForExitAsync();

        const int allGood = 0;
        if (proc.ExitCode == allGood) return;

        var errors = await proc.StandardError.ReadToEndAsync();
        throw new ApplicationException(errors);
    }
}