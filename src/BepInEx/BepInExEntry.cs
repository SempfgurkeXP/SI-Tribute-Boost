using System;
using System.Collections.Generic;
using System.IO;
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

            StripAutoComments();

            new Harmony(BoostInfo.Guid).PatchAll(typeof(BepInExEntry).Assembly);

            Logger.LogInfo(
                "Loaded: QualityBonus=" + BoostSettings.QualityBonus +
                ", ExtraDraw=" + BoostSettings.ExtraDraw +
                ", ExtraPick=" + BoostSettings.ExtraPick);
        }

        // BepInEx always writes "# Setting type" / "# Default value" lines into the .cfg.
        // They add nothing here, so remove them again after the file was written.
        private void StripAutoComments()
        {
            try
            {
                Config.Save();
                string path = Config.ConfigFilePath;
                if (!File.Exists(path)) return;

                string[] lines = File.ReadAllLines(path);
                List<string> kept = new List<string>();
                foreach (string line in lines)
                {
                    if (line.StartsWith("# Setting type:", StringComparison.Ordinal)) continue;
                    if (line.StartsWith("# Default value:", StringComparison.Ordinal)) continue;
                    kept.Add(line);
                }
                if (kept.Count != lines.Length)
                    File.WriteAllLines(path, kept.ToArray());
            }
            catch (Exception e)
            {
                Logger.LogWarning("Could not tidy config file: " + e.Message);
            }
        }
    }
}
