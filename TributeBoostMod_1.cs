using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HarmonyLib;
using LoG;
using MelonLoader;

[assembly: MelonInfo(typeof(TributeBoost.TributeBoostMod), "Tribute Boost", "0.1.0", "SempfgurkeXP",
    "https://github.com/SempfgurkeXP/SI-Tribute-Boost")]
[assembly: MelonGame(null, null)]

namespace TributeBoost
{
    public class TributeBoostMod : MelonMod
    {
        // Einstellungen, ueber UserData\MelonPreferences.cfg aenderbar
        internal static MelonPreferences_Entry<int> QualityBonus;
        internal static MelonPreferences_Entry<int> ExtraDraw;
        internal static MelonPreferences_Entry<int> ExtraPick;
        internal static MelonPreferences_Entry<bool> DebugLog;

        public override void OnInitializeMelon()
        {
            MelonPreferences_Category cat = MelonPreferences.CreateCategory("TributeBoost");
            QualityBonus = cat.CreateEntry("QualityBonus", 1,
                description: "Zusatz auf das Tribute-Qualitaetslevel (gilt fuer Spieler und KI)");
            ExtraDraw = cat.CreateEntry("ExtraDraw", 0,
                description: "Zusaetzliche Tribute-Token, die pro Seek-Tribute-Order angeboten werden");
            ExtraPick = cat.CreateEntry("ExtraPick", 0,
                description: "Zusaetzliche Token, die du davon behalten darfst (maximal so viele wie angeboten)");
            DebugLog = cat.CreateEntry("DebugLog", false,
                description: "Loggt, welcher Qualitaets-Eintrag aus den Spieldaten benutzt wird");

            LoggerInstance.Msg(
                "geladen: QualityBonus=" + QualityBonus.Value +
                ", ExtraDraw=" + ExtraDraw.Value +
                ", ExtraPick=" + ExtraPick.Value);
        }
    }

    // Patch A: Qualitaetslevel erhoehen.
    // Wirkt auf PlayerState.TributeQuality und damit auf Spieler, KI-Planung und Seek Tribute.
    [HarmonyPatch(typeof(PlayerState), "CalculateTributeBaseQualityLevel")]
    internal static class Patch_BaseQuality
    {
        private static void Postfix(ref int __result)
        {
            __result += TributeBoostMod.QualityBonus.Value;
        }
    }

    // Optional: mehr angebotene / behaltene Token (Standard 0 = aus).
    [HarmonyPatch]
    internal static class Patch_TributeParameters
    {
        private static MethodBase TargetMethod()
        {
            // Ueberladung (PlayerState, GameDatabase, GameRules)
            foreach (MethodInfo m in typeof(DemandTributeUtils).GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                if (m.Name == "GetDemandTributeParameters" && m.GetParameters().Length == 3)
                    return m;
            }
            return null;
        }

        private static readonly HashSet<string> Seen = new HashSet<string>();

        private static void Postfix(ref DemandTributeUtils.TributeParameters __result)
        {
            if (!__result.IsAvailable) return;

            if (TributeBoostMod.DebugLog.Value)
            {
                string key = __result.Draw + "/" + __result.Pick + "/" + __result.Quality;
                if (Seen.Add(key))
                    MelonLogger.Msg("Seek Tribute vor ExtraDraw/ExtraPick: Draw=" + __result.Draw +
                                    " Pick=" + __result.Pick + " Quality(inkl. Bonus)=" + __result.Quality);
            }

            int extraDraw = TributeBoostMod.ExtraDraw.Value;
            int extraPick = TributeBoostMod.ExtraPick.Value;
            if (extraDraw == 0 && extraPick == 0) return;

            __result.Draw += extraDraw;
            __result.Pick = Math.Min(__result.Pick + extraPick, __result.Draw);
        }
    }

    // Nur Diagnose: zeigt, welcher Datensatz fuer welches Level gewaehlt wird.
    [HarmonyPatch]
    internal static class Patch_Debug_GetSelection
    {
        private static readonly HashSet<string> Seen = new HashSet<string>();

        private static MethodBase TargetMethod()
        {
            // Ueberladung (CardGenerationData, GameDatabase, int qualityLevel)
            foreach (MethodInfo m in typeof(CardGenerationDataExtensions).GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                ParameterInfo[] ps = m.GetParameters();
                if (m.Name == "GetSelection" && ps.Length == 3 && ps[2].ParameterType == typeof(int))
                    return m;
            }
            return null;
        }

        private static void Postfix(TributeQualityStaticData __result, int qualityLevel)
        {
            if (!TributeBoostMod.DebugLog.Value || __result == null) return;

            string key = qualityLevel + "->" + __result.TributeQuality;
            if (!Seen.Add(key)) return;

            StringBuilder values = new StringBuilder();
            foreach (var w in __result.ValueWeights)
            {
                if (values.Length > 0) values.Append(", ");
                values.Append(w.Value.ToString("0.##"));
            }
            MelonLogger.Msg("angefragtes Level " + qualityLevel +
                            " -> Eintrag mit Quality " + __result.TributeQuality +
                            ", Wertliste: " + values);
        }
    }

    // Anzeige: Tooltip "Draw X, Keep Y" beim Seek-Tribute-Order an ExtraDraw/ExtraPick anpassen.
    // Die Methode liegt in Game.Client (UI) und wird per Reflection gesucht.
    [HarmonyPatch]
    internal static class Patch_TributeTooltip
    {
        private static MethodBase _target;
        private static bool _logged;

        private static bool Prepare()
        {
            return FindTarget() != null;
        }

        private static MethodBase TargetMethod()
        {
            return FindTarget();
        }

        private static MethodBase FindTarget()
        {
            if (_target != null) return _target;

            foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (asm.GetName().Name != "Game.Client") continue;

                Type[] types;
                try { types = asm.GetTypes(); }
                catch (ReflectionTypeLoadException e) { types = e.Types; }

                foreach (Type t in types)
                {
                    if (t == null || t.Name != "UIContext") continue;
                    foreach (MethodInfo m in t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
                    {
                        if (m.Name == "BindTributeDrawUIContext" && m.GetParameters().Length == 7)
                        {
                            _target = m;
                            return m;
                        }
                    }
                }
            }
            return null;
        }

        // Argumente (0-basiert): 0 Container, 1 Icon, 2 Rang-Text, 3 Draw, 4 Keep, 5 Qualitaet, 6 Order-Slot
        private static void Prefix(ref int __3, ref int __4)
        {
            if (__3 <= 0 && __4 <= 0) return; // Order gerade nicht verfuegbar

            int extraDraw = TributeBoostMod.ExtraDraw.Value;
            int extraPick = TributeBoostMod.ExtraPick.Value;
            if (extraDraw == 0 && extraPick == 0) return;

            __3 += extraDraw;
            __4 = Math.Min(__4 + extraPick, __3);

            if (!_logged && TributeBoostMod.DebugLog.Value)
            {
                _logged = true;
                MelonLogger.Msg("Tooltip-Patch aktiv: Draw=" + __3 + ", Keep=" + __4);
            }
        }
    }
}
