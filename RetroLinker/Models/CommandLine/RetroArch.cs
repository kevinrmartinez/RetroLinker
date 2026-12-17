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
using RetroLinker.Translations;
using static RetroLinker.Models.CommandLine.ParserUtils;
// ReSharper disable InconsistentNaming

namespace RetroLinker.Models.CommandLine;

public static partial class ManagerRetroArch
{
    #region Constants

    public const char Fullscreen_Short = 'f';
    public const string Fullscreen_Long = "fullscreen";
    public const string Accessibility_Long = "accessibility";
    public const string LoadMenuError_Long = "load-menu-on-error";
    public const char Verbose_Short = 'v';
    public const string Verbose_Long = "verbose";
    public const string LogFile_Long = "log-file";
    public const char Config_Short = 'c';
    public const string Config_Long = "config";
    public const string AppendConfig_Long = "appendconfig";
    public const char Libretro_Short = 'L';
    public const string Libretro_Long = "libretro";
    public const string NoPatch_Long = "no-patch";
    public const char Ups_Short = 'U';
    public const string Ups_Long = "ups";
    public const string Bps_Long = "bps";
    public const string Ips_Long = "ips";
    public const string Xd_Long = "xdelta";
    public const string Subsys_Long = "subsystem";

    #endregion

    #region CommandLineTips

    public static string RaFullscreen_Tip => $"{FormattedShortOpt(Fullscreen_Short)}, {FormattedLongOpt(Fullscreen_Long)}\n" +
                                             resRaCommandLine.Fullscreen_Help;
    public static string RaAccessibility_Tip => $"{FormattedLongOpt(Accessibility_Long)}\n" +
                                                resRaCommandLine.Accessibility_Help;
    public static string RaLoadMenuError_Tip => $"{FormattedLongOpt(LoadMenuError_Long)}\n" +
                                                resRaCommandLine.LoadMenuError_Help;
    public static string RaVerbose_Tip => $"{FormattedShortOpt(Verbose_Short)}, {FormattedLongOpt(Verbose_Long)}\n" +
                                          resRaCommandLine.Verbose_Help;
    public static string RaLogFile_Tip => $"{FormattedLongOpt(LogFile_Long)}\n" + resRaCommandLine.LogFile_Help;
    public static string RaConfig_Tip => $"{FormattedShortOpt(Config_Short)}, {FormattedLongOpt(Config_Long)}\n" +
                                         resRaCommandLine.Config_Help;
    public static string RaAppendConfig_Tip => $"{FormattedLongOpt(AppendConfig_Long)}\n" +
                                               resRaCommandLine.AppendConfig_Help;
    public static string RaLibretro_Tip => $"{FormattedShortOpt(Libretro_Short)}, {FormattedLongOpt(Libretro_Long)}\n" +
                                           resRaCommandLine.Libretro_Help;
    public static string RaNoPatch_Tip => $"{FormattedLongOpt(NoPatch_Long)}\n" + resRaCommandLine.NoPatch_Help;
    public static string RaUpsPatch_Tip => $"{FormattedShortOpt(Ups_Short)}, {FormattedLongOpt(Ups_Long)}\n" +
                                           resRaCommandLine.Ups_Help;
    public static string RaBpsPatch_Tip => $"{FormattedLongOpt(Bps_Long)}\n" + resRaCommandLine.Bps_Help;
    public static string RaIpsPatch_Tip => $"{FormattedLongOpt(Ips_Long)}\n" + resRaCommandLine.Ips_Help;
    public static string RaXdPatch_Tip => $"{FormattedLongOpt(Xd_Long)}\n" + resRaCommandLine.Xd_Help;
    public static string RaSubsys_Tip => $"{FormattedLongOpt(Subsys_Long)}\n" + resRaCommandLine.Subsys_Help;

    #endregion

    private static string FormatRaCommand(RetroArch? raParams) {
        return (raParams is null)
            ? string.Empty
            : RetroLinkerParser.FormatCommandLine(raParams, RetroLinkerUnParsing);
    }

    private static string BuildCommandRaG1() {
        var group1 = RetroArch.GetGroup1(_userLinkParameters);
        return FormatRaCommand(group1);
    }

    private static string BuildCommandRaG2() {
        var group2 = RetroArch.GetGroup2(_userLinkParameters);
        return FormatRaCommand(group2);
    }

    private static string BuildCommandRaG3() {
        var group3 = RetroArch.GetGroup3(_userLinkParameters);
        return FormatRaCommand(group3);
    }

    private static string BuildCommandRaG4() {
        var group4 = RetroArch.GetGroup4(_userLinkParameters);
        return FormatRaCommand(group4);
    }

    private static string BuildCommandRaG5() {
        var group5 = RetroArch.GetGroup5(_userLinkParameters);
        return FormatRaCommand(group5);
    }

    private static string BuildCommandRaG6() {
        var group6 = RetroArch.GetGroup6(_userLinkParameters);
        return FormatRaCommand(group6);
    }

    /*
     * Due to how CommandLine works, the options are formatted to text sorted by the 'longName' attribute (A->Z)
     * To export the way we want, we'll have to separete the operation in 6:
     * Each operation will just create the text for its group, and everything will be concatenated at the end.
     */
    private class RetroArch
    {
        // Toggles
        [Option(Fullscreen_Short, Fullscreen_Long, Default = false,
            HelpText = "Fullscreen_Help", ResourceType = typeof(Translations.resRaCommandLine))]
        public bool G1_Fullscreen { get; set; }

        [Option(Accessibility_Long, Default = false,
            HelpText = "Accessibility_Help", ResourceType = typeof(Translations.resRaCommandLine))]
        public bool G1_Accessibility { get; set; }

        [Option(LoadMenuError_Long, Default = false,
            HelpText = "LoadMenuError_Help", ResourceType = typeof(Translations.resRaCommandLine))]
        public bool G1_MenuOnError { get; set; }

        [Option(Verbose_Short, Verbose_Long, Default = false,
            HelpText = "Verbose_Help", ResourceType = typeof(Translations.resRaCommandLine))]
        public bool G1_Verbose { get; set; }

        // Log
        [Option(LogFile_Long, HelpText = "LogFile_Help", ResourceType = typeof(Translations.resRaCommandLine))]
        public string? G2_LogFile { get; set; }

        // Config
        [Option(Config_Short, Config_Long, HelpText = "Config_Help", ResourceType = typeof(Translations.resRaCommandLine))]
        public string? G3_Config { get; set; }

        [Option(AppendConfig_Long, Separator = SepPipe,
            HelpText = "AppendConfig_Help", ResourceType = typeof(Translations.resRaCommandLine))]
        public IEnumerable<string>? G3_AppendConfig { get; set; }

        // Core & Content
        [Option(Libretro_Short, Libretro_Long, Required = false, Min = 1, Max = 3,
            HelpText = "Libretro_Help", ResourceType = typeof(Translations.resRaCommandLine))]
        public IEnumerable<string>? G4_Libretro { get; set; }

        // Patch
        [Option(NoPatch_Long, Default = false,
            HelpText = "NoPatch_Help", ResourceType = typeof(Translations.resRaCommandLine))]
        public bool G5_NoPatch { get; set; }

        [Option(Ups_Short, Ups_Long, HelpText = "Ups_Help", ResourceType = typeof(Translations.resRaCommandLine))]
        public string? G5_Ups { get; set; }

        [Option(Bps_Long, HelpText = "Bps_Help", ResourceType = typeof(Translations.resRaCommandLine))]
        public string? G5_Bps { get; set; }

        [Option(Ips_Long, HelpText = "Ips_Help", ResourceType = typeof(Translations.resRaCommandLine))]
        public string? G5_Ips { get; set; }

        [Option(Xd_Long, HelpText = "Xd_Help", ResourceType = typeof(Translations.resRaCommandLine))]
        public string? G5_Xdelta { get; set; }

        // SubSystem
        [Option(Subsys_Long, Separator = SepWhiteSpace,
            HelpText = "Subsys_Help", ResourceType = typeof(Translations.resRaCommandLine))]
        public IEnumerable<string>? G6_SubSystem { get; set; }


        // Methods
        public static RetroArch? GetGroup1(IShortcutParameters? link)
        {
            if (link is null) return null;
            return new RetroArch() {
                G1_Accessibility = link.RaAccessibility,
                G1_Fullscreen = link.RaFullscreen,
                G1_MenuOnError = link.RaMenuOnError,
                G1_Verbose = link.RaVerbose
            };
        }

        public static RetroArch? GetGroup2(IShortcutParameters? link) {
            if (link is not { RaLogFile: not null}) return null;
            return new RetroArch() { G2_LogFile = link.RaLogFile };
        }

        public static RetroArch? GetGroup3(IShortcutParameters? link)
        {
            if (link is null) return null;
            return new RetroArch() {
                G3_Config = link.RaConfig,
                G3_AppendConfig = link.RaAppendedConfig
            };
        }

        public static RetroArch? GetGroup4(IShortcutParameters? link)
        {
            if (link is null) return null;
            List<string> coreAndRom = [link.RaCore];
            if (!string.IsNullOrEmpty(link.RaRom) && link.RaRom != Contentless) coreAndRom.Add(link.RaRom);

            return new RetroArch() {
                G4_Libretro = coreAndRom
            };
        }

        public static RetroArch? GetGroup5(IShortcutParameters? link)
        {
            if (link is not { RaRomPatch: not null }) return null;
            var patchArgs = link.RaRomPatch;
            var retroArch = new RetroArch();
            switch (patchArgs.PatchType)
            {
                case RomPatchType.No_Patch:
                    retroArch.G5_NoPatch = true;
                    break;
                case RomPatchType.UPS:
                    retroArch.G5_Ups = patchArgs.PatchArg;
                    break;
                case RomPatchType.BPS:
                    retroArch.G5_Bps = patchArgs.PatchArg;
                    break;
                case RomPatchType.IPS:
                    retroArch.G5_Ips = patchArgs.PatchArg;
                    break;
                case RomPatchType.XDelta:
                    retroArch.G5_Xdelta = patchArgs.PatchArg;
                    break;
            }

            return retroArch;
        }

        public static RetroArch? GetGroup6(IShortcutParameters? link)
        {
            if (link is not { RaCoreSubsystem: not null}) return null;
            List<string> subsystemAndArgs =
            [
                link.RaCoreSubsystem.Subsystem,
                .. link.RaCoreSubsystem.Args
            ];
            return new RetroArch() { G6_SubSystem = subsystemAndArgs };
        }
    }
}