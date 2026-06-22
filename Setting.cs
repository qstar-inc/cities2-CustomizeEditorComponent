using Colossal.IO.AssetDatabase;
using Colossal.Json;
using Game.Modding;
using Game.Settings;
using StarQ.Shared.Extensions;

namespace CustomizeEditorComponent
{
    [FileLocation("ModsSettings\\StarQ\\" + nameof(CustomizeEditorComponent))]
    [SettingsUITabOrder(GeneralTab, AboutTab, LogTab)]
    public class Setting : ModSetting
    {
        public Setting(IMod mod)
            : base(mod) => SetDefaults();

        public const string GeneralTab = "GeneralTab";
        public const string GeneralGroup = "GeneralGroup";

        public const string AboutTab = "AboutTab";
        public const string InfoGroup = "InfoGroup";

        public const string LogTab = "LogTab";

        //[SettingsUISection(GeneralTab, GeneralGroup)]
        //public bool DisableEffectSource { get; set; } = true;

        public override void SetDefaults()
        {
            //DisableEffectSource = true;
        }

        [SettingsUISection(AboutTab, InfoGroup)]
        public string Status =>
            $"Mod is disabled after game update 1.6.0f1 as it's feature has been added to the base game.";

        [SettingsUISection(AboutTab, InfoGroup)]
        public string NameText => Mod.Name;

        [SettingsUISection(AboutTab, InfoGroup)]
        public string VersionText => VariableHelper.AddDevSuffix(Mod.Version);

        [SettingsUISection(AboutTab, InfoGroup)]
        public string AuthorText => VariableHelper.StarQ;

        [SettingsUIButton]
        [SettingsUIButtonGroup("Social")]
        [SettingsUISection(AboutTab, InfoGroup)]
        public bool BMaCLink
        {
            set => VariableHelper.OpenBMAC();
        }

        //[SettingsUIButton]
        //[SettingsUIButtonGroup("Social")]
        //[SettingsUISection(AboutTab, InfoGroup)]
        //public bool Discord
        //{
        //    set => VariableHelper.OpenDiscord(XXXX);
        //}

        [SettingsUIMultilineText]
        [SettingsUIDisplayName(typeof(LogHelper), nameof(LogHelper.LogText))]
        [SettingsUISection(LogTab, "")]
        public string LogText => string.Empty;

        [Exclude]
        [SettingsUIHidden]
        public bool IsLogMissing
        {
            get => VariableHelper.CheckLog(Mod.Id);
        }

        [SettingsUIButton]
        [SettingsUIDisableByCondition(typeof(Setting), nameof(IsLogMissing))]
        [SettingsUISection(LogTab, "")]
        public bool OpenLog
        {
            set => VariableHelper.OpenLog(Mod.Id);
        }
    }
}
