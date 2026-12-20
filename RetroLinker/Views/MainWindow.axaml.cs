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

using Avalonia.Controls;
using Avalonia.Interactivity;
using RetroLinker.Models.CommandLine;
using RetroLinker.Models.DesktopLink;
using RetroLinker.Models.IO;
using RetroLinker.Models.Settings;
using RetroLinker.Translations;

namespace RetroLinker.Views;

public partial class MainWindow : Window
{
    // Props
    public MainView? PermaView { get; private set; }
    public Settings Settings { get; private set; }

    #region CommandLineTips

    public static string RaFullscreenTip => $"{ManagerRetroArch.Fullscreen_ShortOpt}, {ManagerRetroArch.Fullscreen_LongOpt}\n" +
                                             resRaCommandLine.Fullscreen_Help;
    public static string RaAccessibilityTip => $"{ManagerRetroArch.Accessibility_LongOpt}\n" + resRaCommandLine.Accessibility_Help;
    public static string RaLoadMenuErrorTip => $"{ManagerRetroArch.LoadMenuError_LongOpt}\n" + resRaCommandLine.LoadMenuError_Help;
    public static string RaVerboseTip => $"{ManagerRetroArch.Verbose_ShortOpt}, {ManagerRetroArch.Verbose_LongOpt}\n" +
                                          resRaCommandLine.Verbose_Help;
    public static string RaLogFileTip => $"{ManagerRetroArch.LogFile_LongOpt}\n" + resRaCommandLine.LogFile_Help;
    public static string RaConfigTip => $"{ManagerRetroArch.Config_ShortOpt}, {ManagerRetroArch.Config_LongOpt}\n" +
                                         resRaCommandLine.Config_Help;
    public static string RaAppendConfigTip => $"{ManagerRetroArch.AppendConfig_LongOpt}\n" + resRaCommandLine.AppendConfig_Help;
    public static string RaLibretroTip => $"{ManagerRetroArch.Libretro_ShortOpt}, {ManagerRetroArch.Libretro_LongOpt}\n" +
                                           resRaCommandLine.Libretro_Help;
    public static string RaNoPatchTip => $"{ManagerRetroArch.NoPatch_LongOpt}\n" + resRaCommandLine.NoPatch_Help;
    public static string RaUpsPatchTip => $"{ManagerRetroArch.Ups_ShortOpt}, {ManagerRetroArch.Ups_LongOpt}\n" +
                                           resRaCommandLine.Ups_Help;
    public static string RaBpsPatchTip => $"{ManagerRetroArch.Bps_LongOpt}\n" + resRaCommandLine.Bps_Help;
    public static string RaIpsPatchTip => $"{ManagerRetroArch.Ips_LongOpt}\n" + resRaCommandLine.Ips_Help;
    public static string RaXdPatchTip => $"{ManagerRetroArch.Xd_LongOpt}\n" + resRaCommandLine.Xd_Help;
    public static string RaSubsysTip => $"{ManagerRetroArch.Subsys_LongOpt}\n" + resRaCommandLine.Subsys_Help;

    #endregion

    // Fields
    public bool IsDesigner = true;

    public MainWindow()
    {
        // Constructor for Designer
        InitializeComponent();
        var sTask = Task.Run(FileOps.LoadSettingsFO);
        sTask.Wait();
        Settings = sTask.Result;
        // LanguageManager.SetLocale(Settings.LanguageLocale);
        PermaView = new MainView(this);
        ContBotton.Content = PermaView;
    }

    public MainWindow(bool isDesigner)
    {
        // Constructor used on runtime, this may need a REWRITE
        InitializeComponent();
        IsDesigner = isDesigner;
        if (isDesigner) {
            Settings = new Settings();
            PermaView = null;
            return;
        }

        var sTask = Task.Run(FileOps.LoadSettingsFO);
        sTask.Wait();
        Settings = sTask.Result;
        LanguageManager.SetLocale(Settings.LanguageLocale);
        PermaView = new MainView(this);
        ContBotton.Content = PermaView;
    }

    public MainWindow(MainView mainViewDesigner) : this(true) {
        // Constructor for MainView Designer
        mainViewDesigner.Name = "MainViewDesigner";
    }

    public void SetSettings(Settings settings) => Settings = settings;

    public void ChangeOut(MainViewTypes view)
    {
        ContBotton.IsTransitionReversed = false;
        ContBotton.Content = view switch {
            MainViewTypes.AppendView => new AppendView(this),
            MainViewTypes.PatchesView => new PatchesView(this),
            MainViewTypes.SubsysView => new SubsystemsView(this),
            _ => PermaView
        };
    }

    public void LocaleReload(string locale)
    {
        if (LanguageManager.SetLocale(locale)) return;
        // If ContBotton doesn't drop its transition during locale refresh, both transitions play at the same time
        var ogTransition = ContBotton.PageTransition;
        ContTop.Content = null;
        // TODO: Try to store the active BuildingLink before disposing the view, and restore it for the new MainView
        PermaView?.DisposeResources();
        PermaView = new MainView(this);
        ContBotton.PageTransition = null;
        ContBotton.Content = PermaView;
        ContTop.Content = ContBotton;
        ContBotton.PageTransition = ogTransition;
    }

    private void GoBackToMainView() {
        // Disposal of views only required if the view has native resources
        // https://github.com/AvaloniaUI/Avalonia/discussions/6556
        ContBotton.IsTransitionReversed = true;
        ContBotton.Content = PermaView;
    }

    public void ReturnToMainView() => GoBackToMainView();

    public void ReturnToMainView(UserControl view, IExtraArguments? args)
    {
        if (PermaView is not { } mainView) return;
        IShortcutBuilder buildingRef = mainView.BuildingLink;
        GoBackToMainView();
        switch (view)
        {
            case AppendView:
                buildingRef.RaAppendedConfig = args?.GetArgument<IReadOnlyAppendedConfigList>();
                break;
            case PatchesView:
                buildingRef.RaRomPatch = args?.GetArgument<RomPatchArgs>();
                break;
            case SubsystemsView:
                buildingRef.RaCoreSubsystem = args?.GetArgument<SubsystemArgs>();
                break;
            default:
                // Should not happen
                var viewType = view.GetType();
                Logger.Warn($"A view of type '{viewType}' tried to update arguments");
                break;
        }
    }

    private void MainWindow_OnUnloaded(object? sender, RoutedEventArgs e) {
        SettingsOps.WriteSettings(Settings);
    }
}