using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("CopyPath Lite Setup")]
[assembly: AssemblyVersion("1.0.1.0")]

static class Setup {
    [DllImport("kernel32.dll")]
    static extern ushort GetUserDefaultUILanguage();

    [DllImport("shell32.dll")]
    static extern void SHChangeNotify(int change, uint flags, IntPtr item1, IntPtr item2);

    static readonly string target = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Programs", "ThoXmas.CopyPath");

    static Stream Resource(string name) {
        return Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
    }

    static string[] Labels() {
        string[] lines;
        using (var reader = new StreamReader(Resource("menus.txt")))
            lines = reader.ReadToEnd().Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        CultureInfo culture;
        try { culture = CultureInfo.GetCultureInfo(GetUserDefaultUILanguage()); }
        catch (CultureNotFoundException) { culture = CultureInfo.InvariantCulture; }
        while (culture.Name.Length > 0) {
            foreach (string line in lines)
                if (line.StartsWith(culture.Name + "|", StringComparison.OrdinalIgnoreCase))
                    return line.Split('|');
            culture = culture.Parent;
        }
        return Array.Find(lines, line => line.StartsWith("en|")).Split('|');
    }

    static void Register(string type, string verb, string label, string mode, int icon) {
        string key = @"Software\Classes\" + type + @"\shell\ThoXmas." + verb;
        string exe = Path.Combine(target, "CopyPath.exe");
        string token = mode == "here" ? "%V" : "%1";
        using (var menu = Registry.CurrentUser.CreateSubKey(key)) {
            menu.SetValue("", label);
            menu.SetValue("Icon", Path.Combine(Environment.SystemDirectory, "shell32.dll") + "," + icon);
            menu.SetValue("MultiSelectModel", "Player");
            // Preserve the trailing slash of a drive root before the closing quote.
            using (var command = menu.CreateSubKey("command"))
                command.SetValue("", "\"" + exe + "\" " + mode + " \"" + token + "|\"");
        }
    }

    [STAThread]
    static int Main() {
        try {
            string[] text = Labels();
            Directory.CreateDirectory(target);
            foreach (string name in new[] { "CopyPath.exe", "Uninstall.exe", "CopyPath.cs", "LICENSE" }) {
                using (var input = Resource(name))
                using (var output = File.Create(Path.Combine(target, name)))
                    input.CopyTo(output);
            }
            Register("*", "CopyPath", text[1], "path", 54);
            Register("*", "CopyName", text[2], "name", 70);
            Register("Directory", "CopyPath", text[3], "path", 3);
            Register("Directory", "CopyName", text[4], "name", 38);
            foreach (string type in new[] { "*", "Directory" })
                Register(type, "CopyParent", text[5], "parent", 45);
            Register(@"Directory\Background", "CopyPath", text[6], "here", 260);
            using (var key = Registry.CurrentUser.CreateSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Uninstall\ThoXmas.CopyPath")) {
                key.SetValue("DisplayName", "CopyPath Lite");
                key.SetValue("DisplayVersion", "1.0.1");
                key.SetValue("Publisher", "ThoXmasDev");
                key.SetValue("InstallLocation", target);
                key.SetValue("UninstallString", "\"" + Path.Combine(target, "Uninstall.exe") + "\"");
                key.SetValue("NoModify", 1);
                key.SetValue("NoRepair", 1);
            }
            SHChangeNotify(0x08000000, 0, IntPtr.Zero, IntPtr.Zero);
            string message = text[0] == "zh-Hans" ? "安装完成。右键单击文件或文件夹即可使用。"
                : text[0] == "zh-Hant" ? "安裝完成。以滑鼠右鍵按一下檔案或資料夾即可使用。"
                : "Installed. Right-click a file or folder to use CopyPath Lite.";
            MessageBox.Show(message, "CopyPath Lite", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return 0;
        } catch (Exception error) {
            MessageBox.Show(error.Message, "CopyPath Lite", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
}
