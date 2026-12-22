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

using CommandLine;
using RetroLinker.Models.DesktopLink;
using static RetroLinker.Models.CommandLine.ParserUtils;

namespace RetroLinker.Models.CommandLine;

public static partial class ManagerRetroArch
{
    public const string Contentless = "Contentless";
    private static IShortcutParameters? _userLinkParameters;

    public static ArgFileType ResolveRetroLinkerArg(string arg)
    {
        var fileInfo = IO.FileOps.GetFileInfo(arg);
        if (!fileInfo.Exists) return ArgFileType.Invalid;
        return fileInfo.Extension.Equals(IO.FileOps.GetOutputExt(App.PlatformOs), StringComparison.OrdinalIgnoreCase)
            ? ArgFileType.Link : ArgFileType.Rom;
    }

    [DynamicDependency(Utils.BasicPublicMembers, typeof(RetroArch))]
    [DynamicDependency(Utils.BasicPublicMembers, typeof(Translations.resRaCommandLine))]
    public static string RetroArchCommandBuilder(IShortcutParameters link)
    {
        _userLinkParameters = link;
        var g1 = Task.Run(BuildCommandRaG1);
        var g2 = Task.Run(BuildCommandRaG2);
        var g3 = Task.Run(BuildCommandRaG3);
        var g4 = Task.Run(BuildCommandRaG4);
        var g5 = Task.Run(BuildCommandRaG5);
        var g6 = Task.Run(BuildCommandRaG6);
        Task.WaitAll(g1, g2, g3, g4, g5, g6);
        string[] resultsArray = [g1.Result, g2.Result, g3.Result, g4.Result, g5.Result, g6.Result];

        var correctedResults = new List<string>();
        foreach (var result in resultsArray) {
            // Discard empty results, and shave leading and trailing white-spaces
            if (string.IsNullOrWhiteSpace(result)) continue;
            correctedResults.Add(result.Trim());
        }

        var command = string.Join(SepWhiteSpace, correctedResults);

        _userLinkParameters = null;
        return command;
    }

    public static IShortcutParameters RetroArchCommandParser(string command) => RetroArchCommandParser(command.SplitArgs());

    [DynamicDependency(Utils.BasicPublicMembers, typeof(RetroArch))]
    [DynamicDependency(Utils.BasicPublicMembers, typeof(Translations.resRaCommandLine))]
    public static IShortcutParameters RetroArchCommandParser(string[] commandArray)
    {
        var parsed = RetroLinkerParser.ParseArguments<RetroArch>(commandArray);
        if (parsed.Tag == ParserResultType.NotParsed)
            throw new CommandLineParserException(InvalidArgumentsMessage(string.Join(SepWhiteSpace, commandArray)));
        return new ParsedRetroArch(parsed.Value);
    }
}