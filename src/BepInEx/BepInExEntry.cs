using BepInEx;
using HarmonyLib;
using TributeBoost;

namespace TributeBoost
{
    [BepInPlugin(BoostInfo.Guid, BoostInfo.Name, BoostInfo.Version)]
    public class BepInExEntry : BaseUnityPlugin
    {
        private void Awake()
        {
            BoostLog.Sink = msg => Logger.LogInfo(msg);

            // Settings: BepInEx\config\com.sempfgurkexp.soliuminfernum.tributeboost.cfg
            BoostSettings.QualityBonus = Config.Bind("TributeBoost", "QualityBonus", 1,
                "Bonus added to the tribute quality level (applies to the player and the AI)").Value;
            BoostSettings.ExtraDraw = Config.Bind("TributeBoost", "ExtraDraw", 0,
                "Extra tribute tokens offered per Seek Tribute order").Value;
            BoostSettings.ExtraPick = Config.Bind("TributeBoost", "ExtraPick", 0,
                "Extra tokens you may keep (never more than are offered)").Value;
            BoostSettings.DebugLog = Config.Bind("TributeBoost", "DebugLog", false,
                "Logs which quality data entry is used and the base Draw/Keep values").Value;

            new Harmony(BoostInfo.Guid).PatchAll(typeof(BepInExEntry).Assembly);

            Logger.LogInfo(
                "Loaded: QualityBonus=" + BoostSettings.QualityBonus +
                ", ExtraDraw=" + BoostSettings.ExtraDraw +
                ", ExtraPick=" + BoostSettings.ExtraPick);
        }
    }
}
