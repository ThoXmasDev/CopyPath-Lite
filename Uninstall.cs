using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("CopyPath Lite Uninstall")]
[assembly: AssemblyVersion("1.0.2.0")]

static class Uninstall {
    [DllImport("shell32.dll")]
    static extern void SHChangeNotify(int change, uint flags, IntPtr item1, IntPtr item2);

    static void RemoveUninstaller(string target) {
        string exe = Path.Combine(target, "Uninstall.exe");
        if (!File.Exists(exe)) return;
        if (!String.Equals(exe, Application.ExecutablePath, StringComparison.OrdinalIgnoreCase)) {
            File.Delete(exe);
            return;
        }

        // The running executable stays locked until the confirmation window closes.
        // A separate process waits for that exit and removes only this unique file.
        string temp = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Temp");
        Directory.CreateDirectory(temp);
        string pending = Path.Combine(temp, "CopyPath-" + Guid.NewGuid().ToString("N") + ".tmp");
        const string cleanup = @"
            $parent = Get-Process -Id $env:CopyPathParent -ErrorAction Stop
            [Console]::WriteLine('ready')
            $parent.WaitForExit()
            for ($i = 0; $i -lt 30; $i++) {
                try {
                    Remove-Item -LiteralPath $env:CopyPathPending -ErrorAction Stop
                    exit 0
                } catch { Start-Sleep -Milliseconds 200 }
            }
            exit 1";
        var start = new ProcessStartInfo {
            FileName = Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe"),
            Arguments = "-NoProfile -NonInteractive -Command \"" + cleanup + "\"",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            CreateNoWindow = true
        };
        start.EnvironmentVariables["CopyPathParent"] = Process.GetCurrentProcess().Id.ToString();
        start.EnvironmentVariables["CopyPathPending"] = pending;
        File.Move(exe, pending);
        try {
            using (Process worker = Process.Start(start)) {
                var ready = worker.StandardOutput.ReadLineAsync();
                if (!ready.Wait(10000) || ready.Result != "ready")
                    throw new IOException("Unable to start CopyPath Lite cleanup.");
            }
        } catch {
            File.Move(pending, exe);
            throw;
        }
    }

    [STAThread]
    static int Main() {
        string target = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Programs", "ThoXmas.CopyPath");
        string title = "CopyPath Lite";
        bool zh = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "zh";
        try {
            string prompt = zh ? "卸载 CopyPath Lite 并移除右键菜单？" : "Uninstall CopyPath Lite and remove its context menus?";
            if (MessageBox.Show(prompt, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return 0;

            Environment.CurrentDirectory = Environment.SystemDirectory;
            if (Directory.Exists(target) && (File.GetAttributes(target) & FileAttributes.ReparsePoint) != 0)
                throw new IOException(target);
            foreach (string type in new[] { "*", "Directory", @"Directory\Background" }) {
                foreach (string verb in new[] { "CopyPath", "CopyName", "CopyParent" }) {
                    if (type == @"Directory\Background" && verb != "CopyPath") continue;
                    Registry.CurrentUser.DeleteSubKeyTree(
                        @"Software\Classes\" + type + @"\shell\ThoXmas." + verb, false);
                }
            }
            SHChangeNotify(0x08000000, 0, IntPtr.Zero, IntPtr.Zero);
            foreach (string name in new[] { "CopyPath.exe", "CopyPath.cs", "LICENSE" })
                File.Delete(Path.Combine(target, name));

            RemoveUninstaller(target);
            if (Directory.Exists(target) && Directory.GetFileSystemEntries(target).Length == 0)
                Directory.Delete(target);
            Registry.CurrentUser.DeleteSubKeyTree(
                @"Software\Microsoft\Windows\CurrentVersion\Uninstall\ThoXmas.CopyPath", false);
            MessageBox.Show(zh ? "卸载完成。" : "CopyPath Lite has been uninstalled.", title);
            return 0;
        } catch (Exception error) {
            MessageBox.Show(error.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
}
