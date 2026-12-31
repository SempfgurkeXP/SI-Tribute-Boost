using System;

namespace TributeBoost
{
    internal static class BoostInfo
    {
        public const string Name = "Tribute Boost";
        public const string Version = "0.2.0";
        public const string Author = "SempfgurkeXP";
        public const string Url = "https://github.com/SempfgurkeXP/SI-Tribute-Boost";
        public const string Guid = "com.sempfgurkexp.soliuminfernum.tributeboost";
    }

    // Werte werden beim Start vom jeweiligen Loader (MelonLoader / BepInEx) aus der Config gelesen.
    internal static class BoostSettings
    {
        public static int QualityBonus = 1;
        public static int ExtraDraw = 0;
        public static int ExtraPick = 0;
        public static bool DebugLog = false;
    }

    // Der Loader setzt Sink auf sein eigenes Logging.
    internal static class BoostLog
    {
        public static Action<string> Sink = delegate { };

        public static void Info(string message)
        {
            Sink(message);
        }
    }
}
