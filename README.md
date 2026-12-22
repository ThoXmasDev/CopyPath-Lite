# CopyPath Lite

[简体中文](#简体中文) · [English](#english) · [20 种语言 / Languages](#languages)

## 简体中文

在 Windows 资源管理器里右键复制路径或名称。无需按 Shift，复制结果保留 Windows 反斜杠，不加引号。

| 右键位置 | 菜单 |
| --- | --- |
| 文件 | 复制文件路径、复制文件名（含扩展名）、复制父目录路径 |
| 文件夹 | 复制文件夹路径、复制文件夹名、复制父目录路径 |
| 文件夹空白处 | 复制此处路径 |

### 安装

1. [下载源码 ZIP](https://github.com/ThoXmasDev/CopyPath-Lite/archive/refs/heads/main.zip) 并解压。
2. 在包含 CopyPath.cs 的目录打开 PowerShell，运行 `./install.ps1`。
3. 在资源管理器里重新打开右键菜单。更新时重新运行脚本即可。

安装时自动匹配当前用户的 Windows 显示语言，未支持的语言使用英语。切换显示语言后，重新运行安装脚本即可更新菜单文字。图标来自 Windows，翻译只保存在安装脚本和菜单注册表项中。

已在 Windows 10 上测试。脚本使用系统 .NET Framework 4.x 编译器，将程序和源码放入 %LOCALAPPDATA%/Programs/ThoXmas.CopyPath，只写入当前用户的右键菜单。程序复制后退出。

### 多选

选中多个文件后点「复制文件名」，粘贴时每个名称占一行。同一父目录也会按所选项重复输出。

Windows 会逐项启动程序。程序通过共享内存汇总同类操作，连续 250 毫秒没有新项后写入剪贴板。顺序可能变化，启动间隔过长时可能分批覆盖，短时间内连续复制也可能合并。单批缓冲区为 4 MiB。

### 许可

采用 [MIT-NC](LICENSE)，仅限非商业用途。商业使用须事先获得著作权人书面许可。

## English

Right-click in Windows File Explorer to copy paths or names without holding Shift. Paths keep their Windows backslashes and have no surrounding quotes.

| Right-click | Commands |
| --- | --- |
| File | Copy File Path, Copy File Name (including extension), Copy Parent Folder Path |
| Folder | Copy Folder Path, Copy Folder Name, Copy Parent Folder Path |
| Empty space in a folder | Copy Current Folder Path |

### Install

1. [Download the source ZIP](https://github.com/ThoXmasDev/CopyPath-Lite/archive/refs/heads/main.zip) and extract it.
2. Open PowerShell in the folder containing `CopyPath.cs` and run `./install.ps1`.
3. Reopen the context menu in File Explorer. Run the installer again to update.

The installer uses your Windows display language and falls back to English. Run it again after changing your display language. Windows supplies the icons. Translations live in the installer and the menu registry entries.

Tested on Windows 10. The installer uses the built-in .NET Framework 4.x compiler, stores the program and source in `%LOCALAPPDATA%/Programs/ThoXmas.CopyPath`, and registers menus for the current user only. The program exits after copying.

### Multiple selections

Select several files and choose **Copy File Name** to get one name per line. Copying parent paths repeats the parent for each item.

Explorer starts one process per item. CopyPath Lite groups requests for the same command in a 4 MiB shared buffer and writes to the clipboard after 250 ms without new items. Order may vary. Slow launches can split a selection into batches and overwrite earlier results. Rapid consecutive copies can merge.

### License

[MIT-NC](LICENSE) permits non-commercial use only. Commercial use requires prior written permission from the copyright holder.

## Languages

简体中文 · 繁體中文 · English · 日本語 · 한국어 · Français · Deutsch · Español · Português · Italiano ·
Русский · Українська · Polski · Nederlands · Türkçe · العربية · हिन्दी · Bahasa Indonesia · Tiếng Việt · ไทย
