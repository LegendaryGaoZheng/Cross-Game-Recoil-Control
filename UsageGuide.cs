namespace LegendaryCSharp;

public static class UsageGuide
{
    public static string Text => Localization.IsEnglish ? EnglishText : ChineseText;

    private const string ChineseText =
        """
        使用说明 v3.1.10

        语言
        - 主窗口右上角可以选择中文或 English。
        - 语言选择会保存到主配置，下次启动继续使用。
        - v3.1.5 起，加载通用档案不会再覆盖当前语言。

        热键辅助总开关
        - PageDown：开关热键辅助。
        - 热键总开关关闭时，热键辅助和自定义规则都暂停。
        - 改完参数点“保存全部”，或在当前页单独保存。

        压枪 / 屏息 / 31
        - 压枪：按住侧触发键，再按住左键。
        - 屏息：按住侧触发键时按下屏息键，松开侧键释放。
        - 半自动：按住侧触发键和左键时，按射速节奏工作。
        - 31切枪：滚轮下触发。

        自定义规则与图像识别
        - F2 切换“启用自定义规则”，同时影响持续类、触发类和图像识别类。
        - 自定义规则运行时，热键总开关和“启用自定义规则”都要开启。
        - 图像识别设置位于“自定义规则”页的“图像识别类”。

        档案
        - 通用档案保存热键辅助参数与自定义规则。
        - 旧图像识别档案可以通过“导入配置”读取。导入旧档案前先导出当前整套配置。
        - 档案保存到 Windows 用户数据目录，旧版 exe 旁边的 Profiles 会自动迁移。
        - 导出配置会把当前通用设置和图像识别设置打包成一个 JSON 文件，方便备份或换电脑。
        - 导入配置验证通过后才会写回当前配置并刷新界面。更新前的配置文件保存在 exe 同目录的 .json.bak 文件中。
        - 保存、加载、删除按钮会短暂显示结果，然后自动恢复。

        没反应先看这里
        - 自定义规则未运行时，检查热键总开关和“启用自定义规则”。
        - 在日志中查看总开关键和 F2 的注册结果。若按键被占用，关闭冲突程序后点“保存全部”重试。
        - 若切换开关后提示保存失败，本次切换仍生效。检查程序目录的写入权限后重新保存。

        维护
        - 完整图文教程维护在 docs/usage-guide.md。
        - 界面文字和运行提示维护在 Localization.cs。
        - 改功能、按钮、配置项、热键、触发逻辑或数据位置时，同步改这里和 README。
        """;

    private const string EnglishText =
        """
        Usage Guide v3.1.10

        Language
        - Use the selector in the top-right corner to switch between Chinese and English.
        - The selected language is saved in the main settings and reused next time.
        - Starting with v3.1.5, loading a general profile no longer overwrites the current language.

        Hotkey Master
        - PageDown toggles the hotkey-assisted features.
        - Turning off the hotkey master pauses hotkey-assisted features and custom rules.
        - After changing settings, click Save All or the save button on the current page.

        Recoil / Breath / 31
        - Recoil: hold the side trigger, then hold left click.
        - Breath hold: while the side trigger is held, the configured breath key is held down; it is released when the side trigger is released.
        - Semi-auto: while the side trigger and left click are held, it follows the fire-rate rhythm.
        - 31 swap: triggered by mouse wheel down.

        Custom Rules and Image Recognition
        - F2 toggles Enable custom rules for Continuous, Trigger, and Image Match rules.
        - Custom rules require both the hotkey master and Enable custom rules to be on.
        - Image recognition settings are under Custom Rules > Image Match.

        Profiles
        - General profiles store hotkey-assisted settings and custom rules.
        - Import Config can read legacy image recognition profiles. Export your full current configuration before importing a legacy profile.
        - Profiles are saved in the Windows user data folder. Legacy Profiles beside the exe are migrated automatically.
        - Export Config packages the current general settings and image recognition settings into one JSON file for backup or migration.
        - Import Config validates the file before saving and refreshing the UI. The previous copies of changed settings files are stored beside the executable as .json.bak files.
        - Save, Load, and Delete buttons show a short result and then return to normal.

        Troubleshooting
        - If custom rules are inactive, check the hotkey master and Enable custom rules.
        - Check the log for the master key and F2. If another app uses a key, close it and click Save All to retry.
        - If saving fails after a toggle, the change still applies for this session. Check write access to the app folder and save again.

        Maintenance
        - The full illustrated guide is maintained in docs/usage-guide.md.
        - UI text and runtime messages are maintained in Localization.cs.
        - When features, buttons, settings, hotkeys, trigger logic, or data locations change, update this guide and README together.
        """;
}
