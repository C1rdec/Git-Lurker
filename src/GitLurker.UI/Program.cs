namespace GitLurker.UI;

using System;
using System.Diagnostics;
using GitLurker.Core;

internal static class Program
{
    [STAThread]
    public static int Main()
    {
        var exitCode = new App().Run();

        var architecture = Environment.Is64BitProcess ? "x64" : "x86";
        if (Native.GetModuleHandle($"Winook.Lib.Keyboard.{architecture}.dll") != IntPtr.Zero ||
            Native.GetModuleHandle($"Winook.Lib.Mouse.{architecture}.dll") != IntPtr.Zero)
        {
            // Winook can deadlock in DLL_PROCESS_DETACH if its sender thread held a lock at exit.
            NLog.LogManager.Shutdown();
            using var process = Process.GetCurrentProcess();
            Native.TerminateProcess(process.Handle, unchecked((uint)exitCode));
        }

        return exitCode;
    }
}
