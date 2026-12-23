# CopyPath Lite

[简体中文](#简体中文) · [English](#english) · [20 种语言 / Languages](#languages)

[**下载 Windows 安装包 · Download for Windows**](https://github.com/ThoXmasDev/CopyPath-Lite/releases/latest/download/CopyPath-Lite-Setup.msi)

## 简体中文

在 Windows 资源管理器里右键复制路径或名称。无需按 Shift，复制结果保留 Windows 反斜杠，不加引号。

| 右键位置 | 菜单 |
| --- | --- |
| 文件 | 复制文件路径、复制文件名（含扩展名）、复制父目录路径 |
| 文件夹 | 复制文件夹路径、复制文件夹名、复制父目录路径 |
| 文件夹空白处 | 复制此处路径 |

### 安装

1. [下载 CopyPath-Lite-Setup.msi](https://github.com/ThoXmasDev/CopyPath-Lite/releases/latest/download/CopyPath-Lite-Setup.msi)，双击安装。已有 v1.0.x 可直接升级，无需先卸载。
2. 安装完成后，右键单击文件、文件夹或文件夹空白处即可使用。Windows 11 上如未看到菜单，可选「显示更多选项」。

Windows Installer 只为当前用户安装。安装、复制和卸载均无需 PowerShell 或管理员权限。安装包未签名，Windows 可能显示“未知发布者”。可在[发布页](https://github.com/ThoXmasDev/CopyPath-Lite/releases/latest)核对 SHA-256。

已在 Windows 10 上测试。程序使用 .NET Framework 4.x，位于 `%LOCALAPPDATA%/Programs/ThoXmas.CopyPath`，复制后退出。菜单使用 Windows 自带的图标，资源管理器按显示语言加载 20 种翻译之一，未支持的语言默认使用英语。

### 卸载

在 Windows 设置的「应用和功能」或「安装的应用」中找到 **CopyPath Lite** 并选择卸载，也可以双击安装目录中的 `Uninstall.exe`。确认后由 Windows Installer 移除右键菜单和程序文件，保留目录中的其他文件。

### 从源码构建

在 Windows 上用 PowerShell 运行 `./build.ps1`，输出为 `dist/CopyPath-Lite-Setup.msi`。脚本使用 .NET Framework 4.x 编译器，首次构建会下载并校验 [WiX 3.14.1](https://github.com/wixtoolset/wix3/releases/tag/wix3141rtm)，仅存放在 `dist/`。运行 `./install.ps1` 可构建并安装。

### 多选

选中多个文件后点「复制文件名」，粘贴时每个名称占一行。同一父目录也会按所选项重复输出。

Windows 会逐项启动程序。程序通过共享内存汇总同类操作，连续 250 毫秒没有新项后写入剪贴板。顺序可能变化，启动间隔过长时可能分批覆盖，短时间内连续复制也可能合并。单批缓冲区为 4 MiB。

### 许可

采用 [MITNC-1.0](LICENSE)（`MIT + NO CLAUDE License`，SPDX: `LicenseRef-MITNC-1.0`）：除 Anthropic, PBC 及其关联方、代表其行事的人员与 Claude 相关系统外，所有人均可按 MIT 条款使用、修改、分发和商用。

## English

Right-click in Windows File Explorer to copy paths or names without holding Shift. Paths keep their Windows backslashes and have no surrounding quotes.

| Right-click | Commands |
| --- | --- |
| File | Copy File Path, Copy File Name (including extension), Copy Parent Folder Path |
| Folder | Copy Folder Path, Copy Folder Name, Copy Parent Folder Path |
| Empty space in a folder | Copy Current Folder Path |

### Install

1. [Download CopyPath-Lite-Setup.msi](https://github.com/ThoXmasDev/CopyPath-Lite/releases/latest/download/CopyPath-Lite-Setup.msi) and double-click it. You can upgrade directly from v1.0.x without uninstalling it first.
2. Right-click a file, a folder or empty space in a folder. On Windows 11, try **Show more options** if the commands are missing.

Windows Installer installs for the current user. Installation, copying and removal require neither PowerShell nor administrator privileges. The MSI is unsigned, so Windows may show “Unknown publisher”. Check the SHA-256 hash on the [release page](https://github.com/ThoXmasDev/CopyPath-Lite/releases/latest).

Tested on Windows 10. CopyPath Lite uses .NET Framework 4.x, runs from `%LOCALAPPDATA%/Programs/ThoXmas.CopyPath` and exits after copying. Explorer uses Windows icons and loads the menu labels in one of 20 languages based on the display language, with English as the fallback.

### Uninstall

Find **CopyPath Lite** in Windows Settings under **Apps & features** or **Installed apps** and select **Uninstall**. You can also double-click `Uninstall.exe` in the installation folder. After confirmation, Windows Installer removes the menus and program files, leaving unrelated files in place.

### Build from source

Run `./build.ps1` in PowerShell on Windows to produce `dist/CopyPath-Lite-Setup.msi`. The script uses the .NET Framework 4.x compiler. The first build downloads and verifies [WiX 3.14.1](https://github.com/wixtoolset/wix3/releases/tag/wix3141rtm) in `dist/`. Run `./install.ps1` to build and install.

### Multiple selections

Select several files and choose **Copy File Name** to get one name per line. Copying parent paths repeats the parent for each item.

Explorer starts one process per item. CopyPath Lite groups requests for the same command in a 4 MiB shared buffer and writes to the clipboard after 250 ms without new items. Order may vary. Slow launches can split a selection into batches and overwrite earlier results. Rapid consecutive copies can merge.

### License

[MITNC-1.0](LICENSE) (`MIT + NO CLAUDE License`, SPDX: `LicenseRef-MITNC-1.0`) grants MIT-style permissions—including commercial use—to everyone except Anthropic, PBC, its affiliates, personnel acting on its behalf, and Claude-related systems.

## Languages

简体中文 · 繁體中文 · English · 日本語 · 한국어 · Français · Deutsch · Español · Português · Italiano ·
Русский · Українська · Polski · Nederlands · Türkçe · العربية · हिन्दी · Bahasa Indonesia · Tiếng Việt · ไทย
