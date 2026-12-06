using System.Reflection;
using System.Text;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace RTMadSkills
{
    public class Mod : Verse.Mod
    {
        private const float NumericFieldWidth = 110f;
        private const float UnitLabelWidth = 24f;

        // Registration handle only: the values themselves live in ModSettings.
        public ModSettings settings;

        public Mod(ModContentPack content) : base(content)
        {
            new Harmony("cedaro.MadSkillsPlus").PatchAll(Assembly.GetExecutingAssembly());
            settings = GetSettings<ModSettings>();
        }

        public override string SettingsCategory()
        {
            return "MadSkills_SettingsCategory".Translate();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard list = new Listing_Standard();
            list.Begin(inRect);
            list.ColumnWidth = inRect.width;

            DrawPercentRow(list, "MadSkills_DecayMultiplierLabel", "MadSkills_DecayMultiplierTip", ref ModSettings.decayMultiplier, 0f, 10000f);
            list.CheckboxLabeled("MadSkills_DisableDegradeLabel".Translate(), ref ModSettings.disableDegrade, "MadSkills_DisableDegradeTip".Translate());
            list.CheckboxLabeled("MadSkills_SleepStopDecayingLabel".Translate(), ref ModSettings.sleepStopDecaying, "MadSkills_SleepStopDecayingTip".Translate());

            list.GapLine(12f);

            DrawRow(list, "MadSkills_DailyXPSaturationThresholdLabel", "MadSkills_DailyXPSaturationThresholdTip", ref ModSettings.dailyXPSaturationThreshold, 0f, 100000f);
            DrawPercentRow(list, "MadSkills_SaturatedXPMultiplierLabel", "MadSkills_SaturatedXPMultiplierTip", ref ModSettings.saturatedXPMultiplier, 0f, 10000f);

            list.GapLine(12f);

            DrawRow(list, "MadSkills_RetentionHoursLabel", "MadSkills_RetentionHoursTip", ref ModSettings.retentionHours, 0f, 100000f);
            DrawPercentRow(list, "MadSkills_ExperienceMultiplierLabel", "MadSkills_ExperienceMultiplierTip", ref ModSettings.experienceMultiplier, 1f, 100f);

            list.GapLine(12f);

            DrawRow(list, "MadSkills_OverLimitMarginLabel", "MadSkills_OverLimitMarginTip", ref ModSettings.overLimitMargin, 0f, 10000f);
            DrawRow(list, "MadSkills_OverLimitMarginIncrementLabel", "MadSkills_OverLimitMarginIncrementTip", ref ModSettings.overLimitMarginIncrement, 0f, 10000f);

            DrawTextLine(list, "MadSkills_OverLimitPreviewLabel".Translate(), Color.gray);
            DrawTextLine(list, DecayPreviewLine(20, 6), Color.white);
            DrawTextLine(list, DecayPreviewLine(26, 6), Color.white);

            list.GapLine(12f);

            if (list.ButtonText("MadSkills_ResetDefaults".Translate()))
            {
                ModSettings.Reset();
            }

            list.End();
        }

        // Percent options are stored as floats (0.2 == 20%) but edited as whole percents.
        private static void DrawPercentRow(Listing_Standard list, string labelKey, string tipKey, ref float multiplier, float minPercent, float maxPercent)
        {
            int percent = Mathf.RoundToInt(multiplier * 100f);
            DrawRow(list, labelKey, tipKey, ref percent, minPercent, maxPercent, "%");
            multiplier = percent / 100f;
        }

        // One label/value row: label on the left, numeric field (plus optional unit) on the right,
        // tooltip over the whole row. Rows with a unit keep the same field origin and give up
        // the unit's width, so every input box lines up on the left.
        private static void DrawRow<T>(Listing_Standard list, string labelKey, string tipKey, ref T value, float min, float max, string unit = null) where T : struct
        {
            Rect row = list.GetRect(Text.LineHeight);
            Rect field = row.RightPartPixels(NumericFieldWidth);
            Rect unitRect = default(Rect);
            if (unit != null)
            {
                field.width -= UnitLabelWidth;
                unitRect = new Rect(field.xMax, row.y, UnitLabelWidth, row.height);
            }
            string buffer = value.ToString();

            Widgets.DrawHighlightIfMouseover(row);
            TooltipHandler.TipRegion(row, tipKey.Translate());

            TextAnchor anchor = Text.Anchor;
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(row.LeftPartPixels(Mathf.Max(0f, row.width - NumericFieldWidth - 8f)), labelKey.Translate());
            Text.Anchor = anchor;

            Widgets.TextFieldNumeric(field, ref value, ref buffer, min, max);

            if (unit != null)
            {
                Widgets.Label(unitRect, unit);
            }
        }

        // Preview of the decay the patch will apply, as positive magnitudes, e.g.
        // "20:   12   21:   16   22:   20 ...". Recomputed every frame, so it tracks edits live.
        private static string DecayPreviewLine(int firstLevel, int count)
        {
            StringBuilder line = new StringBuilder();
            for (int i = 0; i < count; i++)
            {
                if (i > 0)
                {
                    line.Append("   ");
                }
                int level = firstLevel + i;
                line.AppendFormat("{0}: {1,4:0.##}", level, -Patch_SkillRecordInterval.DecayPerInterval(level));
            }
            return line.ToString();
        }

        private static void DrawTextLine(Listing_Standard list, string text, Color color)
        {
            Rect rect = list.GetRect(Text.LineHeight);
            TextAnchor anchor = Text.Anchor;
            Color previous = GUI.color;
            Text.Anchor = TextAnchor.MiddleLeft;
            GUI.color = color;
            Widgets.Label(rect, text);
            GUI.color = previous;
            Text.Anchor = anchor;
        }
    }
}
