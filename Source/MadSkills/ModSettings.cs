using Verse;

namespace RTMadSkills
{
    /// <summary>
    /// Persisted settings. Field names double as Scribe keys, values keep the historical
    /// float scale (0.2 == 20%), so configs written by older versions load unchanged.
    /// </summary>
    public class ModSettings : Verse.ModSettings
    {
        public static float decayMultiplier = 1f;
        public static float experienceMultiplier = 1f;
        public static float saturatedXPMultiplier = 0.2f;
        public static float overLimitMargin = 4f;
        public static float overLimitMarginIncrement = 0f;
        public static float dailyXPSaturationThreshold = 4000f;
        public static float retentionHours = 0f;
        public static bool disableDegrade;
        public static bool sleepStopDecaying;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref decayMultiplier, "decayMultiplier", 1f);
            Scribe_Values.Look(ref experienceMultiplier, "experienceMultiplier", 1f);
            Scribe_Values.Look(ref saturatedXPMultiplier, "saturatedXPMultiplier", 0.2f);
            Scribe_Values.Look(ref overLimitMargin, "overLimitMargin", 4f);
            Scribe_Values.Look(ref overLimitMarginIncrement, "overLimitMarginIncrement", 0f);
            Scribe_Values.Look(ref dailyXPSaturationThreshold, "dailyXPSaturationThreshold", 4000f);
            Scribe_Values.Look(ref retentionHours, "retentionHours", 0f);
            Scribe_Values.Look(ref disableDegrade, "disableDegrade", false);
            Scribe_Values.Look(ref sleepStopDecaying, "sleepStopDecaying", false);
        }

        public static void Reset()
        {
            decayMultiplier = 1f;
            experienceMultiplier = 1f;
            saturatedXPMultiplier = 0.2f;
            overLimitMargin = 4f;
            overLimitMarginIncrement = 0f;
            dailyXPSaturationThreshold = 4000f;
            retentionHours = 0f;
            disableDegrade = false;
            sleepStopDecaying = false;
        }
    }
}
