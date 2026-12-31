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

            // Einstellungen: UserData\MelonPreferences.cfg, Abschnitt [TributeBoost]
            MelonPreferences_Category cat = MelonPreferences.CreateCategory("TributeBoost");
            BoostSettings.QualityBonus = cat.CreateEntry("QualityBonus", 1,
                description: "Zusatz auf das Tribute-Qualitaetslevel (gilt fuer Spieler und KI)").Value;
            BoostSettings.ExtraDraw = cat.CreateEntry("ExtraDraw", 0,
                description: "Zusaetzliche Tribute-Token, die pro Seek-Tribute-Order angeboten werden").Value;
            BoostSettings.ExtraPick = cat.CreateEntry("ExtraPick", 0,
                description: "Zusaetzliche Token, die du davon behalten darfst (maximal so viele wie angeboten)").Value;
            BoostSettings.DebugLog = cat.CreateEntry("DebugLog", false,
                description: "Loggt, welcher Qualitaets-Eintrag aus den Spieldaten benutzt wird").Value;

            LoggerInstance.Msg(
                "geladen: QualityBonus=" + BoostSettings.QualityBonus +
                ", ExtraDraw=" + BoostSettings.ExtraDraw +
                ", ExtraPick=" + BoostSettings.ExtraPick);
        }
    }
}
