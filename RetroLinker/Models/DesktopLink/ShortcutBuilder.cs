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

using RetroLinker.Models.IO;
using RetroLinker.Models.Linux;

namespace RetroLinker.Models.DesktopLink;

public class ShortcutBuilder : NotifyPropertyBase, IShortcut, IShortcutBuilder
{
    public string RaExecutable { get; set => SetAndNotify(value, ref field); }
    public string RaRom { get; set => SetAndNotify(value, ref field); }
    public RomPatchArgs? RaRomPatch { get; set => SetAndNotify(value, ref field); }
    public string RaCore { get; set => SetAndNotify(value, ref field); }
    public SubsystemArgs? RaCoreSubsystem { get; set => SetAndNotify(value, ref field); }
    public string? RaConfig { get; set => SetAndNotify(value, ref field); }
    public IReadOnlyAppendedConfigList? RaAppendedConfig { get => ObservableRaAppendedConfig;
        set => SetRaAppendedConfig(value); }
    public bool RaFullscreen { get; set => SetAndNotify(value, ref field); }
    public bool RaMenuOnError { get; set => SetAndNotify(value, ref field); }
    public bool RaAccessibility { get; set => SetAndNotify(value, ref field); }
    public bool RaVerbose { get; set => SetAndNotify(value, ref field); }
    public string? RaLogFile { get; set => SetAndNotify(value, ref field); }
    public string? Description { get; set => SetAndNotify(value, ref field); }
    public string IconPath { get; set => SetAndNotify(value, ref field); }
    public bool TileIcoNameVisible { get; set => SetAndNotify(value, ref field); }
    public bool TileIcoNameDark { get; set => SetAndNotify(value, ref field); }
    public bool TileIcoAllUsers { get; set => SetAndNotify(value, ref field); }
    public bool TileIcoOverwrite { get; set => SetAndNotify(value, ref field); }
    public string? TileIcoImagePath { get; set => SetAndNotify(value, ref field); }

    public bool? CustomEntryName { get; set => SetAndNotify(value, ref field); }
    public bool CustomEntryNameOverride { get; set => SetAndNotify(value, ref field); }
    public string FriendlyName { get; private set => SetAndNotify(value, ref field); }
    public string OutputFileName { get; private set => SetAndNotify(value, ref field); }
    public string OutputPath { get; private set => SetAndNotify(value, ref field); }
    public string OutputDir => IOsLinkParameters.GetOutputDir(this);
    public IReadOnlyList<EnvironmentVariable> EnvironmentVariables => ObservableEnvironmentVariables;

    private ObservableAppendedConfigList? ObservableRaAppendedConfig { get; set => SetAndNotify(value, ref field); }
    private ObservableCollection<EnvironmentVariable> ObservableEnvironmentVariables { get; set => SetAndNotify(value, ref field); }
    private enum RenameBehavior { None, FriendlyEqFilename, InternalPattern }

    // These two are required by the contract, but not used here
    public string RaArguments { get; }
    public string? RaWorkDir { get; }

    public ShortcutBuilder()
    {
        RaExecutable = string.Empty;

        RaArguments = string.Empty;
        RaRom = string.Empty;
        RaCore = string.Empty;

        IconPath = string.Empty;
        FriendlyName = string.Empty;
        OutputFileName = string.Empty;
        OutputPath = string.Empty;
        ObservableEnvironmentVariables = new();
        // RaWorkDir = string.Empty;
        // TileIcoImagePath = string.Empty;

        if (!App.PlatformOs) CustomEntryName = false;
    }

    public ShortcutBuilder(IOsLinkParameters linkParam)
    {
        RaExecutable = linkParam.RaExecutable;

        RaArguments = linkParam.RaArguments;
        // This can throw CommandLineParserException, caller should catch it
        var parsedArguments = CommandLine.ManagerRetroArch.RetroArchCommandParser(RaArguments);
        RaRom = parsedArguments.RaRom;
        RaRomPatch = parsedArguments.RaRomPatch;
        RaCore = parsedArguments.RaCore;
        RaCoreSubsystem = parsedArguments.RaCoreSubsystem;
        RaConfig = parsedArguments.RaConfig;
        ObservableRaAppendedConfig = (parsedArguments.RaAppendedConfig is {} appendedConfigs)
            ? new(appendedConfigs) : new();
        RaFullscreen = parsedArguments.RaFullscreen;
        RaMenuOnError = parsedArguments.RaMenuOnError;
        RaAccessibility = parsedArguments.RaAccessibility;
        RaVerbose = parsedArguments.RaVerbose;
        RaLogFile = parsedArguments.RaLogFile;

        Description = linkParam.Description;
        IconPath = linkParam.IconPath;
        OutputFileName = linkParam.OutputFileName;
        FriendlyName = linkParam.FriendlyName;
        OutputPath = linkParam.OutputPath;      // <= main output (the one in main view)
        ObservableEnvironmentVariables = new(linkParam.EnvironmentVariables);

        var windowsParam =  linkParam as IWindowsLinkParameters;
        RaWorkDir = windowsParam?.RaWorkDir;
        TileIcoNameVisible = windowsParam?.TileIcoNameVisible ?? false;
        TileIcoNameDark = windowsParam?.TileIcoNameDark ?? false;
        TileIcoAllUsers = windowsParam?.TileIcoAllUsers ?? false;
        TileIcoOverwrite = windowsParam?.TileIcoOverwrite ?? false;
        TileIcoImagePath = windowsParam?.TileIcoImagePath;
        // var linuxParam =  linkParam as ILinuxLinkParameters;
        // RaVerbose = linuxParam?.RaVerbose ?? false;
        if (!App.PlatformOs) CustomEntryName = !Linux.DesktopEntryOps.ReverseDesktopEntryName(OutputFileName, stripExt: true, out _);
    }

    private void SetRaAppendedConfig(IReadOnlyList<string>? list) {
        if (list is not ObservableAppendedConfigList observableCollection) return;
        ObservableRaAppendedConfig = observableCollection;
        ManuallyNotify(nameof(RaAppendedConfig));
    }

    /* == Inherited Methods == */
    public bool AddAppendedConfig(string appendedConfigPath) {
        if (ObservableRaAppendedConfig is  null) return false;
        ObservableRaAppendedConfig.Add(appendedConfigPath);
        return true;
    }

    public bool RemoveAppendedConfig(string appendedConfigPath) {
        if (ObservableRaAppendedConfig is  null) return false;
        ObservableRaAppendedConfig.Remove(appendedConfigPath);
        return true;
    }

    public bool ClearAppendedConfig() {
        if (ObservableRaAppendedConfig is  null) return false;
        ObservableRaAppendedConfig.Clear();
        return true;
    }

    public bool AddEnvironmentVariable(EnvironmentVariable envVar) {
        ObservableEnvironmentVariables.Add(envVar);
        return true;
    }

    public bool RemoveEnvironmentVariable(EnvironmentVariable envVar) {
        ObservableEnvironmentVariables.Remove(envVar);
        return true;
    }

    public bool ClearEnvironmentVariables() {
        ObservableEnvironmentVariables.Clear();
        return true;
    }

    /* == Class Methods == */
    private RenameBehavior LinuxRenameBehavior()
    {
        var settings = Settings.SettingsOps.GetCachedSettings();
        var cond1 = !CustomEntryName.GetValueOrDefault();
        var cond2 = !CustomEntryNameOverride && (settings is { LinuxAskRename: false, LinuxAlwaysRename: false });

        if (cond1) return RenameBehavior.InternalPattern;
        else if (cond2) return RenameBehavior.FriendlyEqFilename;
        else return RenameBehavior.None;
    }

    public void SetOutputPath(string fullPath) {
        OutputPath = fullPath;
        OutputFileName = FileOps.GetFileNameFromPath(OutputPath);
        FriendlyName = FileOps.GetFileNameNoExtFromPath(OutputFileName);
    }

    public void SetOutputPathAndFriendlyName(string fullPath, string friendlyName) {
        SetOutputPath(fullPath);
        FriendlyName = friendlyName;
    }

    public void UpdateOutputPathFromFriendlyName(string friendlyName, string? outputDir = null)
    {
        FriendlyName = friendlyName;
        if (string.IsNullOrWhiteSpace(FriendlyName) && !CustomEntryName.GetValueOrDefault()) {
            OutputFileName = string.Empty;
            OutputPath = string.Empty;
        }
        else
        {
            var wrkDir = string.IsNullOrEmpty(outputDir) ? FileOps.ForceGetDirFromPath(OutputPath) : outputDir;
            if (App.PlatformOs) DefaultRename(wrkDir);
            else
            {
                switch (LinuxRenameBehavior())
                {
                    case RenameBehavior.FriendlyEqFilename:
                        DefaultRename(wrkDir);
                        break;
                    case RenameBehavior.InternalPattern:
                        OutputFileName = DesktopEntryOps.StdDesktopEntry(FriendlyName, RaCore) + FileOps.LinLinkExt;
                        OutputPath = FileOps.CombineInputsIntoPath(wrkDir, OutputFileName);
                        break;
                    case RenameBehavior.None:
                    default:
                        break;
                }
            }
        }

        return;

        void DefaultRename(string wrkDir) {
            OutputFileName = FriendlyName + FileOps.GetOutputExt(App.PlatformOs);
            OutputPath = FileOps.CombineInputsIntoPath(wrkDir, OutputFileName);
        }
    }

    public void RestoreRemembered(Settings.RememberedUserChoices userChoices)
    {
        RaFullscreen = userChoices.StoredRaFullscreen.GetValueOrDefault();
        RaMenuOnError = userChoices.StoredRaMenuOnError.GetValueOrDefault();
        RaAccessibility = userChoices.StoredRaAccessibility.GetValueOrDefault();
        RaVerbose = userChoices.StoredVerbose.GetValueOrDefault();
        RaLogFile = userChoices.StoredRaLogFile;
        foreach (var variable in userChoices.StoredEnvironmentVariables)
            AddEnvironmentVariable(variable);
    }
}