using MelonLoader;
using TributeBoost;

[assembly: MelonInfo(typeof(MelonEntry), BoostInfo.Name, BoostInfo.Version, BoostInfo.Author, BoostInfo.Url)]
[assembly: MelonGame(null, null)]

namespace TributeBoost
{
    public class MelonEntry : MelonMod
    {
        public override void OnInitializeMelon()
        {
            BoostLog.Sink = msg => LoggerInstance.Msg(msg);

            // Settings: UserData\MelonPreferences.cfg, section [TributeBoost]
            MelonPreferences_Category cat = MelonPreferences.CreateCategory("TributeBoost");
            BoostSettings.QualityBonus = cat.CreateEntry("QualityBonus", 1,
                description: "Bonus added to the tribute quality level (applies to the player and the AI)").Value;
            BoostSettings.ExtraDraw = cat.CreateEntry("ExtraDraw", 0,
                description: "Extra tribute tokens offered per Seek Tribute order").Value;
            BoostSettings.ExtraPick = cat.CreateEntry("ExtraPick", 0,
                description: "Extra tokens you may keep (never more than are offered)").Value;
            BoostSettings.DebugLog = cat.CreateEntry("DebugLog", false,
                description: "Logs which quality data entry is used and the base Draw/Keep values").Value;

            LoggerInstance.Msg(
                "Loaded: QualityBonus=" + BoostSettings.QualityBonus +
                ", ExtraDraw=" + BoostSettings.ExtraDraw +
                ", ExtraPick=" + BoostSettings.ExtraPick);
        }
    }
}
