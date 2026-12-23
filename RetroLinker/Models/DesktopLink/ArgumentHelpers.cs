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

using RetroLinker.Models.CommandLine;

namespace RetroLinker.Models.DesktopLink;

public interface IExtraArguments
{
    public T? GetArgument<T>()  where T : IExtraArguments {
        if (this is T specificArgument)
            return specificArgument;
        return default;
    }
}

public interface IReadOnlyAppendedConfigList : IReadOnlyList<string>, IExtraArguments;

public class RomPatchArgs(RomPatchType patchType, string patchPath) : IExtraArguments
{
    public RomPatchType PatchType { get; } = patchType;
    public string PatchArg { get; } = patchPath;

    public override string ToString()
    {
        return PatchType switch
        {
            RomPatchType.No_Patch => PatchType.ToString("G").ToLowerInvariant().Replace("_", "-"),
            RomPatchType.None => string.Empty,
            _ => $"{PatchType}={PatchArg}"
        };
    }
}

public class SubsystemArgs(string subsystem, IReadOnlyList<string> args) : IExtraArguments
{
    public string Subsystem { get; } = subsystem;
    public IReadOnlyList<string> Args { get; }  = args;

    public override string ToString() => $"{Subsystem} {string.Join(" ", Args)}";
}

public class AppendedConfigList : List<string>, IReadOnlyAppendedConfigList
{
    public AppendedConfigList() : base() {}
    public AppendedConfigList(IEnumerable<string> collection) : base(collection) {}
    public AppendedConfigList(int capacity) : base(capacity) {}

    public override string ToString() => string.Join(ParserUtils.SepPipe, this);
}

public class ObservableAppendedConfigList : ObservableCollection<string>, IReadOnlyAppendedConfigList
{
    public ObservableAppendedConfigList() : base() {}
    public ObservableAppendedConfigList(IEnumerable<string> collection) : base(collection) {}
    public ObservableAppendedConfigList(List<string> list) : base(list) {}

    public override string ToString() => string.Join(ParserUtils.SepPipe, this);
}

public record EnvironmentVariable(string Key, string Value)
{
    public string Tip => GetLocalizedTip();
    public override string ToString() =>  $"{Key}{EnvSeparator}{Value}"; // Compatible with Windows and POSIX
    public string ToStringPws() =>  $"{ManagerLink.PwsEnvSetter}{Key}{EnvSeparator}{Value.WrapStringBetweenQuotes(doubleQuotes: false)}";
    public string ToStringBash() =>  $"{Key}{EnvSeparator}{Value.ConditionallyQuoteString(os: false, doubleQuotes: false)}";
    public override int GetHashCode() => Key.GetHashCode();

    private string GetLocalizedTip()
    {
        var partB = Key switch
        {
            ManagerRetroArch.VarDirectory => Translations.resRaCommandLine.VarDirectory_Help,
            ManagerRetroArch.VarAssets => Translations.resRaCommandLine.VarAssets_Help,
            ManagerRetroArch.VarAutoConfig => Translations.resRaCommandLine.VarAutoConfig_Help,
            ManagerRetroArch.VarCheats => Translations.resRaCommandLine.VarCheats_Help,
            ManagerRetroArch.VarDatabase => Translations.resRaCommandLine.VarDatabase_Help,
            ManagerRetroArch.VarSystem => Translations.resRaCommandLine.VarSystem_Help,
            ManagerRetroArch.VarVideoFilter => Translations.resRaCommandLine.VarVideoFilter_Help,
            ManagerRetroArch.VarVideoShader => Translations.resRaCommandLine.VarVideoShader_Help,
            _ => string.Empty
        };

        var result = Key;
        if (!string.IsNullOrEmpty(partB)) result += "\n" + partB;
        Logger.Trace(result);
        return result;
    }

    private const char EnvSeparator = '=';
    private const int KeyIndex = 0;
    private const int ValueIndex = 1;

    private static EnvironmentVariable? FromStringArray(string[] array, in string ogArg)
    {
        if (array.Length != 2) {
            Logger.Warn($"Argument is not a valid environment variable: {ogArg}");
            return null;
        }

        array[ValueIndex] = array[ValueIndex].UnwrapStringBetweenQuotes(doubleQuotes: false);
        return new EnvironmentVariable(array[KeyIndex], array[ValueIndex]);
    }

    public static EnvironmentVariable? FromPwsArgument(string pwsArgument) {
        pwsArgument = pwsArgument.Replace(ManagerLink.PwsEnvSetter, "").Trim();
        var env = pwsArgument.Split(EnvSeparator);
        return FromStringArray(env, pwsArgument);
    }

    public static EnvironmentVariable? FromBashArgument(string bashArgument) {
        var env = bashArgument.Trim().Split(EnvSeparator);
        return FromStringArray(env, bashArgument);
    }
}