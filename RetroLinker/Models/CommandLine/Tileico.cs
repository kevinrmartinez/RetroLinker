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
using static RetroLinker.Models.CommandLine.ParserUtils;
// ReSharper disable UnusedAutoPropertyAccessor.Local
// ReSharper disable UnusedMember.Local

namespace RetroLinker.Models.CommandLine;

public static partial class ManagerTileico
{
    private const string Tier1Create = "create";
    private const string Tier1Delete = "delete";
    private const string Tier2Simple = "simple";
    private const string Tier2Custom = "custom";

    #region Abstracts

    private abstract class TileIcoCommand
    {
        protected abstract string CommandString { get; }
        public abstract TileIcoSubcommand Tier2Verb { get; }

        public string[] FormatAsArgsList() {
            var subcommandArgs = Tier2Verb.UnparsedCommandLine();
            return [ CommandString, ..subcommandArgs ];
        }
    }

    private abstract class TileIcoSubcommand
    {
        public abstract string[] UnparsedCommandLine();
    }

    private abstract class CreateSubcommand : TileIcoSubcommand;
    private abstract class DeleteSubcommand : TileIcoSubcommand;

    #endregion

    private enum TileIcoOperation { CreateSimple, CreateCustom, DeleteSimple, DeleteCustom }

    private class Tileico
    {
        public TileIcoCommand Command { get; }

        private Tileico(TileIcoOperation operation, Windows.WindowsLinkParameters linkParameters)
        {
            switch (operation)
            {
                case TileIcoOperation.CreateSimple:
                case TileIcoOperation.CreateCustom:
                    Command = new VerbCreate(operation, linkParameters);
                    break;
                case TileIcoOperation.DeleteSimple:
                case TileIcoOperation.DeleteCustom:
                    Command = new VerbDelete(operation, linkParameters);
                    break;
                default:
                    throw new InvalidOperationException();
            }
        }

        public static string[] FormatParametersAsArgsList(TileIcoOperation operation, Windows.WindowsLinkParameters linkParameters)
        {
            try {
                var instance = new Tileico(operation, linkParameters);
                return instance.Command.FormatAsArgsList();
            }
            catch (Exception ex)
            {
                Logger.Error("Tileico arguments could not be formatted");
                Logger.Error(ex.Message);
                return Array.Empty<string>();
            }
        }


        #region CreateSubClasses

        private class VerbCreate : TileIcoCommand
        {
            protected override string CommandString => Tier1Create;
            public override CreateSubcommand Tier2Verb { get; }

            [DynamicDependency(Utils.BasicPublicMembers, typeof(CreateCustom))]
            public VerbCreate(TileIcoOperation operation, Windows.WindowsLinkParameters linkParameters)
            {
                switch (operation)
                {
                    case TileIcoOperation.CreateSimple:
                        throw new NotImplementedException();
                    case TileIcoOperation.CreateCustom:
                        Tier2Verb = new CreateCustom(linkParameters);
                        break;
                    default:
                        throw new InvalidOperationException();
                }
            }
        }

        private sealed class CreateCustom : CreateSubcommand
        {
            [Option('n', "name", Required = true, HelpText = "Name of the shortcut")]
            public string Name { get; set; }

            [Option('t', "target", Required = true, HelpText = "Path of the shortcut's target")]
            public string Target { get; set; }

            [Option('a', "arguments", HelpText = "Arguments for the shortcut")]
            public IEnumerable<string>? Arguments { get; set; }

            [Option("all-users", Default = false, HelpText = "Create the shortcut for all users")]
            public bool AllUsers { get; set; }

            [Option('i', "icon", HelpText = "Path of the shortcut's icon")]
            public string? Icon { get; set; }

            [Option('I', "image", HelpText = "Path of the image to use on the tile icon")]
            public string? Image { get; set; }

            [Option("overwrite", Default = false, HelpText = "If the shortcut already exists, it will be overwritten")]
            public bool Overwrite { get; set; }

            [Option("name-on-tile-light", Default = false, HelpText = "Display the shortcut name on the tile; light text")]
            public bool NameTileLight { get; set; }

            [Option("name-on-tile-dark", Default = false, HelpText = "Display the shortcut name on the tile; dark text")]
            public bool NameTileDark { get; set; }

            private string[]? altArguments;

            public CreateCustom() {
                // Constructor for formatter
                Name = string.Empty;
                Target = string.Empty;
            }

            public CreateCustom(Windows.WindowsLinkParameters linkParameters)
            {
                Name = linkParameters.FriendlyName;
                Target = linkParameters.RaExecutable;
                Arguments = [linkParameters.RaArguments];
                Icon = linkParameters.IconPath;
                AllUsers = linkParameters.TileIcoAllUsers;
                Overwrite = linkParameters.TileIcoOverwrite;
                Image = linkParameters.TileIcoImagePath;

                if (linkParameters.RaArguments.StartsWith(FormattedPwsOpt(ManagerLink.PwsCommandOpt))) {
                    // Workaround when using powershell
                    altArguments = ArgumentSeparationCorrection(linkParameters.RaArguments);
                    Arguments = null;
                }

                if (!linkParameters.TileIcoNameVisible) return;
                if (!linkParameters.TileIcoNameDark) NameTileLight = true;
                else NameTileDark = true;
            }

            public override string[] UnparsedCommandLine() {
                // This works as long as it's used with ArgumentList.Add
                var unparsed = RetroLinkerParser.FormatCommandLineArgs(this, RetroLinkerUnParsing);
                if (altArguments != null) unparsed = [ "-a", ..altArguments, ..unparsed ];
                return [ Tier2Custom, ..unparsed ];
            }
        }

        #endregion

        #region DeleteSubClasses

        private class VerbDelete : TileIcoCommand
        {
            protected override string CommandString => Tier1Delete;
            public override DeleteSubcommand Tier2Verb { get; } = null!;

            public VerbDelete(TileIcoOperation operation, Windows.WindowsLinkParameters linkParameters)
            {
                switch (operation)
                {
                    case TileIcoOperation.DeleteSimple:
                    case TileIcoOperation.DeleteCustom:
                        throw new NotImplementedException();
                    default:
                        throw new InvalidOperationException();
                }
            }
        }

        #endregion
    }
}