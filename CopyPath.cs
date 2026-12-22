using System;
using System.Collections.Generic;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Threading;
using System.Windows.Forms;

class CopyPath {
    [STAThread]
    static void Main(string[] args) {
        if (args.Length != 2 || !args[1].EndsWith("|")) return;
        string path = args[1].TrimEnd('|');
        switch (args[0]) {
            case "name": path = Path.GetFileName(path); break;
            case "parent": path = Path.GetDirectoryName(path); break;
            case "here": Clipboard.SetText(path); return;
            case "path": break;
            default: return;
        }
        if (string.IsNullOrEmpty(path)) return;
        string name = "ThoXmas.CopyPath." + args[0] + "." + System.Security.Principal.WindowsIdentity.GetCurrent().User.Value;
        using (var gate = new Mutex(false, name + ".lock")) {
            gate.WaitOne();
            using (var map = MemoryMappedFile.CreateOrOpen(name, 4194304))
            using (var stream = map.CreateViewStream())
            using (var reader = new BinaryReader(stream))
            using (var writer = new BinaryWriter(stream)) {
                // Explorer starts one process per item. Only the first stays to copy the batch.
                int end = reader.ReadInt32();
                stream.Position = Math.Max(4, end);
                writer.Write(path);
                int size = (int)stream.Position;
                stream.Position = 0;
                writer.Write(size);
                gate.ReleaseMutex();
                if (end != 0) return;
                while (true) {
                    Thread.Sleep(250);
                    gate.WaitOne();
                    stream.Position = 0;
                    int current = reader.ReadInt32();
                    if (current == size) break;
                    size = current;
                    gate.ReleaseMutex();
                }
                var paths = new List<string>();
                while (stream.Position < size) paths.Add(reader.ReadString());
                Clipboard.SetText(string.Join(Environment.NewLine, paths));
            }
            gate.ReleaseMutex();
        }
    }
}
