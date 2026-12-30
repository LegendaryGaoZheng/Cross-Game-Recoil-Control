# Legendary v3.1.10 使用教程

本文档是项目的主使用教程。README 继续保留版本更新记录，这里集中说明每个功能怎么配置、怎么保存、怎么排查。

请只在本地、授权或训练测试环境中使用本项目。不同程序、系统权限和显示模式会影响热键、截图和输入发送结果，遇到异常时优先看本文档末尾的排查章节。

## 目录

- [首次启动](#首次启动)
- [语言切换](#语言切换)
- [总览与全局开关](#总览与全局开关)
- [压枪](#压枪)
- [半自动](#半自动)
- [屏息](#屏息)
- [31切枪](#31切枪)
- [图像识别](#图像识别)
- [配置档案与日志](#配置档案与日志)
- [重新生成 exe](#重新生成-exe)
- [常见问题](#常见问题)

## 首次启动

1. 找到发行版 exe：

```text
publish\LegendaryCSharp.exe
```

2. 右键 exe，选择“以管理员身份运行”。
3. 启动后先看窗口底部状态栏。正常情况下会显示配置加载、识别扫描状态或等待状态。
4. 改完参数后点“保存全部”，或者在对应页面点单独保存按钮。

## 语言切换

主窗口右上角有语言选择框，可在 `中文` 和 `English` 之间切换。

- 切换后，主界面按钮、标签、状态栏、日志提示、按键选择窗口、取色/框选窗口、调试浮窗和内置使用说明会跟随刷新。
- 语言选择会保存到主配置 `LegendaryCSharp.settings.json`，下次启动继续使用。
- v3.1.5 起，加载通用档案不会再覆盖当前语言；语言只作为全局界面偏好保存。
- 后续如果新增按钮、配置项、状态提示或错误提示，需要同步补充 `Localization.cs` 和 `UsageGuide.cs`。

程序会在 exe 同目录保存当前配置：

```text
LegendaryCSharp.settings.json
LegendaryCSharp.image-recognition.json
```

档案会保存到 Windows 用户数据目录：

```text
%AppData%\Legendary\Profiles
```

## 总览与全局开关

![总览](images/overview.png)

总览页用于快速开关主要功能和跳转配置。

### 热键总开关

- 默认热键：`PageDown`
- 作用范围：压枪、屏息、半自动、31切枪这些热键辅助
- 关闭时也会暂停自定义规则，包括图像识别类规则。

如果要改总开关热键：

1. 在“热键总开关”处点“选择”。
2. 选择支持的按键。
3. 点“保存全部”。

### 热键辅助区域

- “压枪”：控制压枪移动功能。
- “屏息”：控制侧触发键按下时是否自动按住屏息键。
- “半自动”：控制按射速节奏工作的半自动模式。
- “31切枪”：控制滚轮下触发的切枪流程。

每个功能右侧都有“配置”按钮，点击会跳到对应配置页。

### 自定义规则开关

`F2` 切换“启用自定义规则”，同时影响持续类、触发类和图像识别类。规则运行还要求热键总开关处于开启状态。

## 压枪

![压枪配置](images/recoil.png)

压枪放在最前面，因为它是热键辅助里最核心的功能。

### 触发方式

压枪启动条件：

```text
热键总开关开启
+ 总览里勾选“压枪”
+ 按住侧触发键
+ 按住左键
```

松开侧触发键或左键后，压枪停止。

### 参数说明

| 参数 | 说明 |
| --- | --- |
| 侧触发键 | 启动压枪的辅助键，可选 `XButton2`、`XButton1`、`RButton`、`MButton` |
| 射速 | 用来控制每次补偿的节奏，数值越高，补偿循环越密 |
| 垂直力度 | 鼠标向下移动的主要补偿量 |
| 水平力度 | 鼠标左右方向补偿量 |
| 水平模式 | “固定方向”持续向一个方向补偿；“左右交替”按次数左右交替 |

### 弹道预览

右侧“弹道预览”显示的是当前参数对应的压枪移动路径。

- 固定方向：按当前水平和垂直力度累计显示路径。
- 左右交替：水平路径会左右交替显示。
- 预览只用于理解参数方向，不代表所有程序里的真实画面变化。

### 保存方式

改完压枪参数后，可以点：

- “保存压枪”：只保存热键辅助相关配置。
- “保存全部”：保存所有当前配置。

## 半自动

半自动和压枪使用同一组“侧触发键”和“射速”参数。

启动条件：

```text
热键总开关开启
+ 总览里勾选“半自动”
+ 按住侧触发键
+ 按住左键
```

半自动会根据“射速”参数执行节奏控制。  
如果你只想检查半自动是否工作，可以先确认：

- 总览里“半自动”已勾选。
- 侧触发键设置正确。
- `PageDown` 热键总开关处于开启状态。
- 改完参数后已经保存。

## 屏息

![屏息与31切枪](images/breath-cut31.png)

屏息用于在按住侧触发键时同步按住指定屏息键。

启动条件：

```text
热键总开关开启
+ 总览里勾选“屏息”
+ 按住侧触发键
```

### 参数说明

| 参数 | 说明 |
| --- | --- |
| 屏息键 | 要自动按住的键，默认 `L` |

松开侧触发键时，程序会释放屏息键。

## 31切枪

31切枪在“屏息 / 31”页配置。

启动条件：

```text
热键总开关开启
+ 总览里勾选“31切枪”
+ 滚轮下
```

### 参数说明

| 参数 | 说明 |
| --- | --- |
| 31间隔(ms) | 触发后按 `3` 和按 `1` 之间的间隔 |

程序内部有触发间隔保护，避免滚轮连续滚动时重复触发过快。

## 图像识别

图像识别设置位于“自定义规则”页。在“规则类型”中选择“图像识别类”即可看到搜索区域、目标颜色、容差、连续命中、冷却和扫描间隔。容差范围为 0–255，0 只匹配相同 RGB 颜色。规则编辑器的“取色”会直接填入当前草稿的目标颜色。

`F2` 控制整组自定义规则。图像识别类规则与其他自定义规则一样，运行时需要同时开启热键总开关和“启用自定义规则”。

## 配置档案与日志

![配置档案与日志](images/profiles-log.png)

通用档案保存热键辅助参数和自定义规则。上图为旧版界面。旧图像识别档案可以通过“导入配置”读取，文件通常位于 `%APPDATA%\Legendary\Profiles\ImageRecognition` 或旧版 exe 同目录的 `Profiles\ImageRecognition`。

### 保存档案

1. 在档案输入框里输入名称。
2. 点“保存”。
3. 按钮会短暂显示“已保存”，然后恢复。

### 加载档案

1. 在下拉框里选择档案。
2. 点“加载”。
3. 按钮会短暂显示“已加载”，然后恢复。

### 删除档案

1. 选择档案。
2. 点“删除”。
3. 删除后点“刷新”可以重新读取列表。

### 导入 / 导出配置文件

这组按钮用于整套配置的备份和迁移。导入旧的单项档案前，先导出当前整套配置。

1. 点“导出配置”，程序会把当前通用设置和图像识别设置保存成一个 JSON 文件。
2. 点“导入配置”，选择之前导出的 JSON 文件。
3. 导入后程序会写回当前配置、刷新界面、重新注册热键，并立即应用运行参数。
4. 导入也兼容旧的完整配置 JSON、通用配置 JSON 和图像识别配置 JSON。

导入会先验证文件。每个被替换的配置文件会在 exe 同目录留下一份 `.json.bak`。恢复时先退出程序，再用备份文件替换对应的 `.json`。

### 运行信息

运行信息区域会显示：

- 当前取色
- 最后命中
- 日志

日志会自动限制最大行数，避免运行太久拖慢界面。

从 v3.1.10 起，启动日志会显示版本号、总开关键和 F2 各自的注册结果，以及输入监听状态。若热键注册失败，请先检查是否重复打开了程序，或有其他软件占用了同一个键。解除占用后点击“保存全部”即可重试。

切换总开关或自定义规则时，如果状态栏提示保存失败，本次切换仍然生效。确认程序目录可写后再点击“保存全部”。反馈问题时，请附上版本号、复现步骤和相关日志，隐去个人路径。

## 重新生成 exe

如果你修改了源码，需要重新生成发行版 exe。

### PowerShell

```powershell
cd C:\Users\Legen\Desktop\LegendaryCSharp
.\.dotnet-cli\dotnet.exe build
.\.dotnet-cli\dotnet.exe publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

生成位置：

```text
publish\LegendaryCSharp.exe
```

如果你的系统 PATH 里有 dotnet，也可以直接用：

```powershell
dotnet build
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

## 常见问题

### 热键没反应

优先检查：

- 是否以管理员身份运行。
- `PageDown` 热键总开关是否开启。
- 总览里对应功能是否勾选。
- 改完参数后是否保存。
- 侧触发键是否和你实际按的键一致。

### 图像识别没启动

确认热键总开关和“启用自定义规则”都处于开启状态，并检查“已添加的规则”列表。

### 图像识别扫描中但不触发

优先检查：

- 搜索区域是否框对。
- 目标颜色是否真实来自当前画面。
- 容差是否过低。
- 连续命中是否过高。
- 冷却是否过大。

### 图像识别反应比间隔慢

间隔不是最终反应时间。最终耗时还包括：

- 截图耗时
- 搜色耗时
- 连续命中次数
- 触发冷却
- 输入发送和目标程序响应
- Windows 调度误差

### 加载档案后按钮变成“已加载”且不能点

v3.1.5 已处理这个问题。按钮反馈只会短暂变色，不会永久禁用。

### GitHub 上为什么没有 exe

仓库 `.gitignore` 会忽略：

```text
bin/
obj/
.dotnet-cli/
*.exe
```

这是正常的。GitHub 仓库放源码，exe 建议放到 GitHub Releases。

---

# Legendary v3.1.10 Usage Guide

This is the main usage guide for the project. The README keeps the release history, while this document focuses on configuration, saving, and troubleshooting.

Use this project only in local, authorized, or training environments. Different programs, system permissions, and display modes can affect hotkeys, screenshots, and input sending. If anything behaves unexpectedly, start with the troubleshooting section at the end.

## Contents

- [First Launch](#first-launch)
- [Language Switching](#language-switching)
- [Overview And Global Switches](#overview-and-global-switches)
- [Recoil](#recoil)
- [Semi-Auto](#semi-auto)
- [Breath Hold](#breath-hold)
- [31 Swap](#31-swap)
- [Image Recognition](#image-recognition)
- [Profiles And Logs](#profiles-and-logs)
- [Rebuild The Exe](#rebuild-the-exe)
- [FAQ](#faq)

## First Launch

1. Find the release executable:

```text
publish\LegendaryCSharp.exe
```

2. Right-click the exe and choose **Run as administrator**.
3. After launch, check the status bar at the bottom. It normally shows settings loaded, recognition scan status, or waiting status.
4. After changing parameters, click `保存全部 / Save All`, or click the save button on the corresponding page.

## Language Switching

The top-right corner of the main window has a language selector. You can switch between `中文` and `English`.

- After switching, main labels, buttons, status bar, log messages, key picker, color picker, region selector, debug overlays, and the built-in guide follow the selected language.
- The language selection is saved to `LegendaryCSharp.settings.json` and reused next time.
- Starting with v3.1.5, loading a general profile no longer overwrites the current language. Language is saved only as a global UI preference.
- When adding new buttons, settings, status messages, or error messages later, update `Localization.cs` and `UsageGuide.cs` together.

The program saves current configuration beside the exe:

```text
LegendaryCSharp.settings.json
LegendaryCSharp.image-recognition.json
```

Profiles are saved under the Windows user data folder:

```text
%AppData%\Legendary\Profiles
```

## Overview And Global Switches

![Overview](images/overview.png)

The overview page is used to quickly toggle major features and jump to configuration pages.

### Hotkey Master

- Default hotkey: `PageDown`
- Scope: recoil, breath hold, semi-auto, and 31 swap.
- Turning it off also pauses custom rules, including Image Match rules.

To change the master hotkey:

1. Click `选择 / Select` beside `热键总开关 / Hotkey Master`.
2. Choose a supported key.
3. Click `保存全部 / Save All`.

### Hotkey Assist Area

- `压枪 / Recoil`: controls recoil movement.
- `屏息 / Breath Hold`: automatically holds the breath key while the side trigger is held.
- `半自动 / Semi-Auto`: runs the semi-auto rhythm according to fire rate.
- `31切枪 / 31 Swap`: controls the wheel-down swap flow.

Each feature has a `配置 / Config` button on the right. Click it to jump to the corresponding settings page.

### Custom Rules Switch

`F2` toggles Enable custom rules for Continuous, Trigger, and Image Match rules. Custom rules also require the hotkey master to be on.

## Recoil

![Recoil Settings](images/recoil.png)

Recoil is listed first because it is the core hotkey-assisted feature.

### Trigger Conditions

Recoil starts when all of the following are true:

```text
Hotkey Master is on
+ Recoil is checked in Overview
+ Side trigger is held
+ Left click is held
```

Recoil stops when the side trigger or left click is released.

### Parameters

| Parameter | Description |
| --- | --- |
| Side Trigger | The helper key used to start recoil. Options include `XButton2`, `XButton1`, `RButton`, and `MButton`. |
| Fire Rate | Controls the rhythm of each compensation step. Higher values mean denser compensation loops. |
| Vertical Force | Main downward mouse movement compensation. |
| Horizontal Force | Left-right mouse movement compensation. |
| Horizontal Mode | `Fixed Direction` keeps moving in one direction. `Alternating` alternates left and right by step count. |

### Trajectory Preview

The right-side trajectory preview shows the recoil movement path generated by the current parameters.

- Fixed Direction: accumulates the current horizontal and vertical values.
- Alternating: displays a left-right alternating horizontal path.
- The preview is only for understanding parameter direction. It does not represent the real image behavior of every target program.

### Saving

After changing recoil parameters, you can click:

- `保存压枪 / Save Recoil`: saves only hotkey-assisted settings.
- `保存全部 / Save All`: saves all current settings.

## Semi-Auto

Semi-auto uses the same `Side Trigger` and `Fire Rate` parameters as recoil.

Trigger conditions:

```text
Hotkey Master is on
+ Semi-Auto is checked in Overview
+ Side trigger is held
+ Left click is held
```

Semi-auto follows the rhythm defined by `Fire Rate`.

If you only want to check whether semi-auto is working, confirm:

- `半自动 / Semi-Auto` is checked in Overview.
- Side trigger is configured correctly.
- `PageDown` hotkey master is on.
- Parameters have been saved after changes.

## Breath Hold

![Breath Hold And 31 Swap](images/breath-cut31.png)

Breath hold presses and holds the configured breath key while the side trigger is held.

Trigger conditions:

```text
Hotkey Master is on
+ Breath Hold is checked in Overview
+ Side trigger is held
```

### Parameters

| Parameter | Description |
| --- | --- |
| Breath Key | The key to hold automatically. Default is `L`. |

When the side trigger is released, the program releases the breath key.

## 31 Swap

31 swap is configured on the `屏息 / 31` page.

Trigger conditions:

```text
Hotkey Master is on
+ 31 Swap is checked in Overview
+ Mouse wheel down
```

### Parameters

| Parameter | Description |
| --- | --- |
| 31 Interval (ms) | Delay between pressing `3` and pressing `1` after the trigger. |

There is an internal trigger interval guard to avoid repeated triggers caused by rapid wheel scrolling.

## Image Recognition

Image recognition settings are on the Custom Rules tab. Choose Image Match under Rule Type to view the search region, target color, tolerance, hit streak, cooldown, and scan interval. Tolerance ranges from 0 to 255. A value of 0 requires an exact RGB match. Pick Color fills the target color in the rule draft.

`F2` controls all custom rules. Image Match rules also require both the hotkey master and Enable custom rules to be on.

## Profiles And Logs

![Profiles And Logs](images/profiles-log.png)

General profiles store hotkey-assisted settings and custom rules. The screenshot shows an older version. Import Config can read legacy image recognition profiles, usually found in `%APPDATA%\Legendary\Profiles\ImageRecognition` or in `Profiles\ImageRecognition` beside the older executable.

### Save Profile

1. Enter a name in the profile input box.
2. Click `保存 / Save`.
3. The button briefly displays `已保存 / Saved`, then returns to normal.

### Load Profile

1. Select a profile in the dropdown.
2. Click `加载 / Load`.
3. The button briefly displays `已加载 / Loaded`, then returns to normal.

### Delete Profile

1. Select a profile.
2. Click `删除 / Delete`.
3. After deleting, click `刷新 / Refresh` to reload the list.

### Import / Export Configuration File

These buttons are for full configuration backup and migration. Export your current configuration before importing an older partial profile.

1. Click `导出配置 / Export Config` to save the current general settings and image recognition settings into one JSON file.
2. Click `导入配置 / Import Config`, then select a previously exported JSON file.
3. After import, the app writes the values back to the current settings, refreshes the UI, registers hotkeys again, and applies runtime settings immediately.
4. Import also supports older full settings JSON files, general settings JSON files, and image recognition settings JSON files.

Import validates the file before saving. Each replaced settings file keeps a `.json.bak` copy beside the executable. To restore a backup, close the app and replace the corresponding `.json` with that backup.

### Runtime Info

The runtime info area shows:

- Picked color
- Last match
- Log

The log automatically limits the maximum retained line count so the UI will not slow down after long sessions.

Starting with v3.1.10, the startup log shows the app version, registration results for the master key and F2, and the input hook status. If registration fails, check for a second copy of the app or another program using the same key. Close the conflicting app and click **Save All** to retry.

If saving fails after you toggle the master switch or custom rules, the change still applies for this session. Check write access to the app folder and click **Save All** again. When reporting a problem, include your version, the steps to reproduce it and the relevant log lines. Redact personal paths.

## Rebuild The Exe

If you modify source code, rebuild the release executable.

### PowerShell

```powershell
cd C:\Users\Legen\Desktop\LegendaryCSharp
.\.dotnet-cli\dotnet.exe build
.\.dotnet-cli\dotnet.exe publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

Output path:

```text
publish\LegendaryCSharp.exe
```

If `dotnet` is available in your system PATH, you can also use:

```powershell
dotnet build
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

## FAQ

### Hotkeys Do Not Respond

Check first:

- Whether the program is running as administrator.
- Whether the `PageDown` hotkey master is on.
- Whether the corresponding feature is checked in Overview.
- Whether parameters were saved after changes.
- Whether the side trigger matches the key you are actually pressing.

### Image Recognition Does Not Start

Check that the hotkey master and Enable custom rules are both on, and that the rule appears in the added rules list.

### Image Recognition Scans But Does Not Trigger

Check first:

- Whether the search region is correct.
- Whether the target color is truly picked from the current screen.
- Whether tolerance is too low.
- Whether hit streak is too high.
- Whether cooldown is too large.

### Image Recognition Is Slower Than The Interval

Interval is not final reaction time. Final time also includes:

- Screenshot time
- Color-search time
- Hit-streak count
- Trigger cooldown
- Input sending and target-program response
- Windows scheduling variance

### After Loading A Profile, The Button Gets Stuck As Loaded

This has been fixed in v3.1.5. Button feedback only changes color briefly and does not permanently disable the button.

### Why There Is No Exe On GitHub

The repository `.gitignore` ignores:

```text
bin/
obj/
.dotnet-cli/
*.exe
```

This is normal. The GitHub repository should store source code. The exe is better uploaded to GitHub Releases.
