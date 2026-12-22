using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("CopyPath Lite Uninstall")]
[assembly: AssemblyVersion("1.0.1.0")]

static class Uninstall {
    [DllImport("shell32.dll")]
    static extern void SHChangeNotify(int change, uint flags, IntPtr item1, IntPtr item2);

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

            // Windows locks the running image. Move only this executable to the
            // user's local temporary folder, on the same volume as the install.
            string exe = Path.Combine(target, "Uninstall.exe");
            if (File.Exists(exe)) {
                string temp = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Temp");
                Directory.CreateDirectory(temp);
                File.Move(exe, Path.Combine(temp, "CopyPath-" + Guid.NewGuid().ToString("N") + ".tmp"));
            }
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
