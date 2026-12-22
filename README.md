# CopyPath Lite

[简体中文](#简体中文) · [English](#english) · [20 种语言 / Languages](#languages)

[**下载 Windows 安装包 · Download for Windows**](https://github.com/ThoXmasDev/CopyPath-Lite/releases/latest/download/CopyPath-Lite-Setup.exe)

## 简体中文

在 Windows 资源管理器里右键复制路径或名称。无需按 Shift，复制结果保留 Windows 反斜杠，不加引号。

| 右键位置 | 菜单 |
| --- | --- |
| 文件 | 复制文件路径、复制文件名（含扩展名）、复制父目录路径 |
| 文件夹 | 复制文件夹路径、复制文件夹名、复制父目录路径 |
| 文件夹空白处 | 复制此处路径 |

### 安装

1. [下载 CopyPath-Lite-Setup.exe](https://github.com/ThoXmasDev/CopyPath-Lite/releases/latest/download/CopyPath-Lite-Setup.exe)，双击安装。无需解压、管理员权限或 PowerShell。
2. 看到安装完成提示后，右键单击文件、文件夹或文件夹空白处即可使用。

安装包未签名，Windows 可能显示“未知发布者”。可在[发布页](https://github.com/ThoXmasDev/CopyPath-Lite/releases/latest)核对 SHA-256。更新或切换 Windows 显示语言后，重新运行安装包即可。菜单支持 20 种语言，其他语言默认使用英语。图标来自 Windows。

已在 Windows 10 上测试。程序使用 .NET Framework 4.x，安装到当前用户的 `%LOCALAPPDATA%/Programs/ThoXmas.CopyPath`，复制后退出。要从源码构建安装包，在项目目录运行 `./build.ps1`，输出位于 `dist/`。运行 `./install.ps1` 可构建并安装。

### 卸载

在 Windows 设置的「应用和功能」或「安装的应用」中找到 **CopyPath Lite**，选择卸载。也可以双击 `%LOCALAPPDATA%/Programs/ThoXmas.CopyPath/Uninstall.exe`。确认后会移除当前用户的菜单和程序文件。关闭卸载完成窗口后，Windows PowerShell 会自动删除本次卸载产生的临时文件并退出。不会清理其他临时文件。若系统策略阻止 PowerShell 启动，卸载会报错并保留卸载入口。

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

1. [Download CopyPath-Lite-Setup.exe](https://github.com/ThoXmasDev/CopyPath-Lite/releases/latest/download/CopyPath-Lite-Setup.exe) and double-click it. No extraction, administrator access or PowerShell required.
2. After confirmation, right-click a file, a folder or empty space in a folder.

The installer is unsigned. Windows may show “Unknown publisher”. Check the SHA-256 hash on the [release page](https://github.com/ThoXmasDev/CopyPath-Lite/releases/latest). Run the installer again to update or apply a new Windows display language. Menus support 20 languages and default to English. Windows supplies the icons.

Tested on Windows 10. The app uses .NET Framework 4.x, installs to `%LOCALAPPDATA%/Programs/ThoXmas.CopyPath` for the current user and exits after copying. To build from source, run `./build.ps1` in the project directory. The installer appears in `dist/`. Run `./install.ps1` to build and install.

### Uninstall

Find **CopyPath Lite** in Windows Settings under **Apps & features** or **Installed apps** and select **Uninstall**. You can also double-click `%LOCALAPPDATA%/Programs/ThoXmas.CopyPath/Uninstall.exe`. Confirm to remove the current user's menus and program files. The running uninstaller moves to `%LOCALAPPDATA%/Temp` as a disposable `CopyPath-*.tmp` file.

### Multiple selections

Select several files and choose **Copy File Name** to get one name per line. Copying parent paths repeats the parent for each item.

Explorer starts one process per item. CopyPath Lite groups requests for the same command in a 4 MiB shared buffer and writes to the clipboard after 250 ms without new items. Order may vary. Slow launches can split a selection into batches and overwrite earlier results. Rapid consecutive copies can merge.

### License

[MIT-NC](LICENSE) permits non-commercial use only. Commercial use requires prior written permission from the copyright holder.

## Languages

简体中文 · 繁體中文 · English · 日本語 · 한국어 · Français · Deutsch · Español · Português · Italiano ·
Русский · Українська · Polski · Nederlands · Türkçe · العربية · हिन्दी · Bahasa Indonesia · Tiếng Việt · ไทย
