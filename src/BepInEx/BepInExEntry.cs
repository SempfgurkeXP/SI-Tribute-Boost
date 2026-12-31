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

            // Einstellungen: BepInEx\config\com.sempfgurkexp.soliuminfernum.tributeboost.cfg
            BoostSettings.QualityBonus = Config.Bind("TributeBoost", "QualityBonus", 1,
                "Zusatz auf das Tribute-Qualitaetslevel (gilt fuer Spieler und KI)").Value;
            BoostSettings.ExtraDraw = Config.Bind("TributeBoost", "ExtraDraw", 0,
                "Zusaetzliche Tribute-Token, die pro Seek-Tribute-Order angeboten werden").Value;
            BoostSettings.ExtraPick = Config.Bind("TributeBoost", "ExtraPick", 0,
                "Zusaetzliche Token, die du davon behalten darfst (maximal so viele wie angeboten)").Value;
            BoostSettings.DebugLog = Config.Bind("TributeBoost", "DebugLog", false,
                "Loggt, welcher Qualitaets-Eintrag aus den Spieldaten benutzt wird").Value;

            new Harmony(BoostInfo.Guid).PatchAll(typeof(BepInExEntry).Assembly);

            Logger.LogInfo(
                "geladen: QualityBonus=" + BoostSettings.QualityBonus +
                ", ExtraDraw=" + BoostSettings.ExtraDraw +
                ", ExtraPick=" + BoostSettings.ExtraPick);
        }
    }
}
