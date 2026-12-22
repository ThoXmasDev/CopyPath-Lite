using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

// Build-time tool: add native string resources that Explorer can load without running CopyPath.
static class MenuResources {
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern IntPtr BeginUpdateResource(string file, bool deleteExisting);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern bool UpdateResource(IntPtr update, IntPtr type, IntPtr name, ushort language,
                                      byte[] data, uint size);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern bool EndUpdateResource(IntPtr update, bool discard);

    static void Main() {
        IntPtr update = BeginUpdateResource("dist/CopyPath.exe", false);
        if (update == IntPtr.Zero) throw new Win32Exception();
        try {
            var translations = new Dictionary<int, byte[]>();
            foreach (string line in File.ReadAllLines("menus.txt")) {
                string[] fields = line.Split('|');
                if (fields.Length != 7) throw new InvalidDataException(line);
                // RT_STRING block 1 contains 16 length-prefixed UTF-16 strings. IDs 1..6 are our verbs.
                var block = new StringBuilder();
                for (int i = 0; i < 16; i++) {
                    string text = i >= 1 && i <= 6 ? fields[i] : "";
                    block.Append((char)text.Length).Append(text);
                }
                translations.Add(CultureInfo.GetCultureInfo(fields[0]).LCID, Encoding.Unicode.GetBytes(block.ToString()));
            }
            // Prevent Windows from choosing another installed language before English.
            byte[] english = translations[CultureInfo.GetCultureInfo("en").LCID];
            foreach (CultureInfo culture in CultureInfo.GetCultures(CultureTypes.NeutralCultures)) {
                if (culture.Name != "" && culture.LCID != 0x1000 && !translations.ContainsKey(culture.LCID))
                    translations.Add(culture.LCID, english);
            }
            foreach (var item in translations) {
                byte[] data = item.Value;
                if (!UpdateResource(update, (IntPtr)6, (IntPtr)1, (ushort)item.Key, data, (uint)data.Length))
                    throw new Win32Exception();
            }
        } catch {
            EndUpdateResource(update, true);
            throw;
        }
        if (!EndUpdateResource(update, false)) throw new Win32Exception();
    }
}
