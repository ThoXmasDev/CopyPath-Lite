using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

static class Uninstall {
    [STAThread]
    static int Main() {
        try {
            // Windows Installer owns the files, including this launcher, and confirms removal.
            Process.Start(Path.Combine(Environment.SystemDirectory, "msiexec.exe"), "/x " + Product.Code);
            return 0;
        } catch (Exception error) {
            MessageBox.Show(error.Message, "CopyPath Lite", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
}
