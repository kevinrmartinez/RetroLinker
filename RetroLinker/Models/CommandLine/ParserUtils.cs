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

namespace RetroLinker.Models.CommandLine;

public static class ParserUtils
{
    public const char SepWhiteSpace = ' ';
    public const char SepPipe = '|';

    public static string FormattedShortOpt(char shortOpt) => $"-{shortOpt}";
    public static string FormattedLongOpt(string longOpt) => $"--{longOpt}";
    public static string FormattedPwsOpt(string pwsOpt) => $"-{pwsOpt}";

    public static string InvalidArgumentsMessage(string argument)
        => $"Invalid arguments, or not formatted correctly: '{argument}'";

    /// <summary> General purpose parser. </summary>
    internal static readonly Parser RetroLinkerParser = new(sett => {
        // sett.AutoHelp = false;
        // sett.AutoVersion = false;
        sett.HelpWriter = null;
        sett.CaseSensitive = true;
        sett.IgnoreUnknownArguments = false;
    });

    /// <summary> General purpose unparser. </summary>
    /// <param name="settings"></param>
    /// <remarks>This method is meant to be passed to <see cref="UnParserExtensions.FormatCommandLine{T}(Parser,T,System.Action{UnParserSettings})"/>.</remarks>
    internal static void RetroLinkerUnParsing(UnParserSettings settings) {
        settings.PreferShortName = true;
        settings.UseEqualToken = false;
        settings.SkipDefault = true;
    }

    internal static string[] ArgumentSeparationCorrection(string ogArgs) {
        var newSplit = ogArgs.SplitArgs(keepQuote: true);
        return newSplit;
    }

    internal static string[] ArgumentSeparationCorrection(string[] ogArgs) {
        var oneLine = string.Join(' ',  ogArgs);
        return ArgumentSeparationCorrection(oneLine);
    }
}