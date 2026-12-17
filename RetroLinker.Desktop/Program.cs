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

using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia;
using Optris.Icons.Avalonia;
using Optris.Icons.Avalonia.FontAwesome7;
using RetroLinker.Models.IO;

namespace RetroLinker.Desktop;

class Program
{
    // https://anthonysimmon.com/programmatically-elevate-dotnet-app-on-any-platform/
    // pkexec
    // Fields
    private const string EmptyValue = "N/A";
    private const string KeyBuildDate = "BuildDateUTC";
    private static readonly Assembly AppAssembly = typeof(Program).Assembly;
    private static readonly AssemblyName AppAssemblyName = AppAssembly.GetName();
    private static readonly string AppName = AppAssemblyName.Name ?? EmptyValue;
    private static readonly string AppVersionFull = AppAssembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? EmptyValue;
    private static readonly string[] AppVersionSplit = AppVersionFull.Split('+');
    private static readonly string AppVersion = (AppVersionSplit.Length > 1)
        ? AppVersionSplit[Index.Start]
        : AppAssemblyName.Version?.ToString(3) ?? EmptyValue;

    private static readonly string LogFileName = $"{AppName}.log";
    private static readonly string LogFile = FileOps.CombineInputsIntoPath(AppDomain.CurrentDomain.BaseDirectory, LogFileName);
    private static readonly string LogFileBakName = $"{LogFileName}.bak";
    private static readonly string LogFileBak = FileOps.CombineInputsIntoPath(AppDomain.CurrentDomain.BaseDirectory, LogFileBakName);
    private const string LogDebug = "debug";
    private static readonly string[] DebugNames = [LogDebug, $"{LogDebug}.txt"];

    #region APP

    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static int Main(string[] args)
    {
        SetUpLogger();
        Logger.Info($"{AppName} v{AppVersion}");

        // For exceptions on non-UI threads that are not task-based
        AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
        {
            var exception = e.ExceptionObject as Exception;
            var message = $"Unhandled domain exception (terminating: {e.IsTerminating})";
            var snd = sender?.ToString() ?? "NULL";
            Logger.Crit(message, snd);
            Logger.Crit(exception);
            if (e.IsTerminating) Logger.Close();
        };

        // For exceptions thrown inside Task.Run or other async operations that are never awaited or observed
        TaskScheduler.UnobservedTaskException += (sender, e) => {
            Logger.Error("An unobserved task exception occured:");
            Logger.Error(e.Exception);
            e.SetObserved();
        };

        Logger.Trace("Starting AvaloniaApp");
#if DEBUG
        // If the Try-Catch is used during debugging, the program will successfully exit whenever something crashes,
        // Invalidating the purpose of the debugger lol
        var appExit = BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);
#else
        int appExit = 1;
        // For exceptions that forces the UI to stop
        try
        {
            appExit = BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        catch (Exception e)
        {
            Logger.Crit($"{AppName} has crashed to desktop with the following error:");
            Logger.Crit(e);
        }
#endif

        // App Closing
        Logger.Close();
        return appExit;
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
    {
        IconProvider.Current.Register<FontAwesome7IconProvider>();
        var builder = AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .AfterSetup(AppCallback)
#if DEBUG
            .LogToTrace()
#endif
            .WithInterFont();

        if (OperatingSystem.IsLinux() && Environment.GetEnvironmentVariable("WAYLAND_EXPERIMENTAL") is not null) {
            builder = builder.UseWayland();
        }

        return builder;
    }

    private static void AppCallback(AppBuilder obj) {
        var instance = obj.Instance as App;
        instance?.SetAppInfo(GetAppInfo());
    }

    #endregion

    // Logging
    private static void SetUpLogger()
    {
        if (FileOps.LogFileIsWritable(LogFile))
        {
            Logger.SetLogFile(LogFile);
            if (FileOps.PathAlreadyExistsAndNotEmpty(Logger.LogFile)) {
                if (FileOps.PathAlreadyExists(LogFileBak)) FileOps.DeleteFile(LogFileBak);
                FileOps.MoveFile(Logger.LogFile, LogFileBak);
            }
        }

#if DEBUG
        Logger.SetDebugTracing(true);
        Logger.Debug("Running with DEBUG compiler flag");
#else
        Logger.SetDebugTracing(IsDebugTracing());
#endif
        Logger.AutoFlush = true;
    }

    private static bool IsDebugTracing()
    {
        if (AppVersion.Contains("-dev")) {
            Logger.Debug("Running a development build; DEBUG enabled");
            return true;
        }
        var files = FileOps.GetFilesInDirectory(FileOps.BaseDir, $"{LogDebug}");
        if (files.Count == 0) return false;
        var debug = files.Any(CompareName);
        if (debug) Logger.Debug("Running with a debug file; DEBUG enabled");
        return debug;

        bool CompareName(System.IO.FileInfo fileInfo)
        {
            foreach (var name in DebugNames)
                if (name.Equals(fileInfo.Name, StringComparison.InvariantCultureIgnoreCase))
                    return true;
            return false;
        }
    }

    // AppInfo
    private static DateTime? GetBuildDateOfAssembly()
    {
        /* Solution thanks to Gérald Barré (aka. meziantou)
         * https://www.meziantou.net/getting-the-date-of-build-of-a-dotnet-assembly-at-runtime.htm
         */
        var buildDateAtt = AppAssembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .First(a => a.Key == KeyBuildDate).Value;
        if (long.TryParse(buildDateAtt, out var buildDateTicks)) {
            return DateTime.FromBinary(buildDateTicks);     // Date is set in UTC
        }

        Logger.Warn("App build bate was requested, but it could not be accessed");
        return null;
    }

    private static string? GetGitHashOfRepo() {
        if (AppVersionSplit.Length > 1) return AppVersionSplit[1];

        Logger.Warn("Hash of git repo was requested, but it could not be accessed");
        return null;
    }

    private static AppInformation GetAppInfo()
    {
        var isRunningAdmin = OperatingSystem.IsWindows()
            ? Models.Windows.NativeAccess.IsWindowsProcessElevated()
            : Models.Linux.NativeAccess.IsUnixProcessElevated();
        var fullName = AppAssemblyName.FullName;
        var buildDate = GetBuildDateOfAssembly();
        var gitHash = GetGitHashOfRepo();
        return new AppInformation(fullName, AppName, AppVersion, isRunningAdmin, buildDate, gitHash);
    }
}
