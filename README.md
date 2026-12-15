# 小鹤双拼 + 小鹤音形（Windows 微软拼音）

给系统自带的「微软拼音」挂上**小鹤双拼**方案，再挂上**小鹤音形**词库，全程不装第三方输入法、不需要管理员权限、不动系统文件。

![界面](https://img.shields.io/badge/Windows-10%20%2F%2011-2b6cf6) ![.NET](https://img.shields.io/badge/.NET%20Framework-4.8%2B-2b6cf6) ![大小](https://img.shields.io/badge/体积-30%20KB-00a05f)

## 包含什么

| 文件 | 说明 |
| --- | --- |
| `小鹤双拼配置工具.exe` | 绿色单文件，30 KB，双击即用，无需安装、无需管理员权限 |
| `使用说明.txt` | 图文步骤，随 exe 一起发人最省事 |
| `词库\win10微软拼音小鹤音形词库.dat` | 微软拼音「用户自定义短语」格式的音形词库（约 387 KB） |
| `src\MainForm.cs` | 工具的 C# 源码，用系统自带编译器即可重编 |
| `app.ico` | 程序图标 |

## 第一部分：挂小鹤双拼

1. 双击 `小鹤双拼配置工具.exe`。
2. 点「一键配置小鹤双拼」，看到「配置成功」即可。
3. 手动选一次方案（系统限制，程序无法代做）：
   **设置 → 时间和语言 → 语言和区域 → 中文(简体) → 语言选项 → 微软拼音 → 选项 → 双拼 → 小鹤双拼**
   程序里的「打开输入法设置」按钮可直接跳过去。
4. 双拼未生效时，注销或重启一次。

程序写入的内容只有一项，且只作用于当前用户：

```
HKEY_CURRENT_USER\Software\Microsoft\InputMethod\Settings\CHS
    UserDefinedDoublePinyinScheme0 = 小鹤双拼*2*^*iuvdjhcwfg^xmlnpbksqszxkrltvyovt
```

勾选「同时开启双拼模式」时，额外把同目录的 `Enable Double Pinyin` 设为 `1`。写入后程序会立刻读回校验，不一致就报错，不会“假成功”。

## 第二部分：挂小鹤音形词库

1. 右键任务栏输入法的「中」/「英」图标 → **用户自定义短语**。
2. 点「导入」，选择 `词库\win10微软拼音小鹤音形词库.dat`。
3. 在列表里找到拼音是 `aa` 的那条，把拼音改成 `a`，保存退出。
4. 之后按「音 + 形」的方式打字，高频字词可直接上屏。

## 还原

- 双拼：程序里点「移除自定义方案」，或把输入法切回全拼；
- 音形：在「用户自定义短语」里删掉导入的词条。

两项都只对当前登录用户生效，同机换账号需要重做。

## 从源码编译

不依赖 Visual Studio，用 Windows 自带的 .NET Framework 编译器即可：

```powershell
& "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319\csc.exe" `
  /target:winexe /platform:anycpu /optimize+ /codepage:65001 `
  /win32icon:app.ico /out:小鹤双拼配置工具.exe `
  /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll src\MainForm.cs
```

## 来源与致谢

- 双拼注册表方案的做法来自社区流传的教程（**散步de鹤** 的整理）；
- 音形词库与「导入后在 `aa` 词条改拼音为 `a`」的操作思路，来自开源项目 **xhyx**（`win10自带输入法挂小鹤双拼再挂音形`）；
- 本仓库的图形工具与说明由 apple9299 编写，把上面两步手动流程做成一键操作并加了状态检测、写后校验与一键还原。

词库版权归原作者，此处仅作个人使用与备份，未做修改。若原作者不希望被转载，联系后可立即移除。

## 免责

注册表操作可回退，但仍建议动手前先确认你知道怎么还原。工具只写 `HKEY_CURRENT_USER` 下的一项，不触碰系统全局设置。
