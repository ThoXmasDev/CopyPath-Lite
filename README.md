# CopyPath Lite

在 Windows 资源管理器里右键复制路径或名称。无需按 Shift，复制结果保留 Windows 反斜杠，不加引号。

| 右键位置 | 菜单 |
| --- | --- |
| 文件 | 复制文件路径、复制文件名（含扩展名）、复制父目录路径 |
| 文件夹 | 复制文件夹路径、复制文件夹名、复制父目录路径 |
| 文件夹空白处 | 复制此处路径 |

## 安装

1. [下载源码 ZIP](https://github.com/ThoXmasDev/CopyPath-Lite/archive/refs/heads/main.zip) 并解压。
2. 在包含 CopyPath.cs 的目录打开 PowerShell，运行 `./install.ps1`。
3. 在资源管理器里重新打开右键菜单。更新时重新运行脚本即可。

已在 Windows 10 上测试。脚本使用系统 .NET Framework 4.x 编译器，将程序和源码放入 %LOCALAPPDATA%/Programs/ThoXmas.CopyPath，只写入当前用户的右键菜单。程序复制后退出。

## 多选

选中多个文件后点「复制文件名」，粘贴时每个名称占一行。同一父目录也会按所选项重复输出。

Windows 会逐项启动程序。程序通过共享内存汇总同类操作，连续 250 毫秒没有新项后写入剪贴板。顺序可能变化，启动间隔过长时可能分批覆盖，短时间内连续复制也可能合并。单批缓冲区为 4 MiB。

## 许可

采用 [MIT-NC](LICENSE)，仅限非商业用途。商业使用须事先获得著作权人书面许可。
