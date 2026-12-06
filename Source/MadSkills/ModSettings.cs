using HarmonyLib;
using RimWorld;
using Verse;
using UnityEngine;
using System.Reflection;
using System.Collections.Generic;

namespace RTMadSkills
{
    public class ModSettings : Verse.ModSettings
    {
        public static bool disableDegrade = false;
        public static bool sleepStopDecaying = false;
        private static int decayMultiplierPercentage = 0;
        private static int experienceMultiplierPercentage = 100;
        private static int saturatedXPMultiplierPercentage = 20;
        public static float DecayMultiplier
        {
            get
            {
                return decayMultiplierPercentage / 100.0f;
            }
        }
        public static float ExperienceMultiplier
        {
            get
            {
                return experienceMultiplierPercentage / 100.0f;
            }
        }
        public static float SaturatedXPMultiplier
        {
            get
            {
                return saturatedXPMultiplierPercentage / 100.0f;
            }
        }
        public static float dailyXPSaturationThreshold = 4000.0f;
        public static float retentionHours = 0f;
        public static float overlimitXPMultiplier = 1f;

        public override void ExposeData()
        {
            float multiplier_shadow = DecayMultiplier;
            float experienceMultiplier_shadow = ExperienceMultiplier;
            float saturatedXPMultiplier_shadow = SaturatedXPMultiplier;
            Scribe_Values.Look(ref disableDegrade, "disableDegrade", false);
            Scribe_Values.Look(ref sleepStopDecaying, "sleepStopDecaying", false);
            Scribe_Values.Look(ref retentionHours, "retentionHours", 0);
            Scribe_Values.Look(ref overlimitXPMultiplier, "overlimitXPMultiplier", 1f);
            Scribe_Values.Look(ref multiplier_shadow, "decayMultiplier", 1f);
            Scribe_Values.Look(ref experienceMultiplier_shadow, "experienceMultiplier", 1f);
            Scribe_Values.Look(ref saturatedXPMultiplier_shadow, "saturatedXPMultiplier", .2f);
            Scribe_Values.Look(ref dailyXPSaturationThreshold, "dailyXPSaturationThreshold", 4000);
            decayMultiplierPercentage = Mathf.RoundToInt(multiplier_shadow * 100);
            experienceMultiplierPercentage = Mathf.RoundToInt(experienceMultiplier_shadow * 100);
            saturatedXPMultiplierPercentage = Mathf.RoundToInt(saturatedXPMultiplier_shadow * 100);
            Patch_SkillRecordLearnRateFactor.powerCache.Clear();
            base.ExposeData();
        }

        public string SettingsCategory()
        {
            return "MadSkills_SettingsCategory".Translate();
        }

        public void DoSettingsWindowContents(Rect rect)
        {
            Listing_Standard list = new Listing_Standard(GameFont.Small);
            list.ColumnWidth = rect.width / 2;
            list.Begin(rect);
            list.Gap();
            {
                string buffer = decayMultiplierPercentage.ToString();
                Rect rectLine = list.GetRect(Text.LineHeight);
                Rect rectLeft = rectLine.LeftHalf().Rounded();
                Rect rectRight = rectLine.RightHalf().Rounded();
                Rect rectPercent = rectRight.RightPartPixels(Text.LineHeight);
                rectRight = rectRight.LeftPartPixels(rectRight.width - Text.LineHeight);
                Widgets.DrawHighlightIfMouseover(rectLine);
                TooltipHandler.TipRegion(rectLine, "MadSkills_DecayMultiplierTip".Translate());
                TextAnchor anchorBuffer = Text.Anchor;
                Text.Anchor = TextAnchor.MiddleLeft;
                Widgets.Label(rectLeft, "MadSkills_DecayMultiplierLabel".Translate());
                Text.Anchor = anchorBuffer;
                Widgets.TextFieldNumeric(rectRight, ref decayMultiplierPercentage, ref buffer, 0, 10000);
                Widgets.Label(rectPercent, "%");
            }
            list.Gap();
            list.CheckboxLabeled(
                "MadSkills_DisableDegradeLabel".Translate(),
                ref disableDegrade,
                "MadSkills_DisableDegradeTip".Translate());
            list.CheckboxLabeled(
                "MadSkills_SleepStopDecayingLabel".Translate(),
                ref sleepStopDecaying,
                "MadSkills_SleepStopDecayingTip".Translate());
            list.Gap();
            {
                string buffer = dailyXPSaturationThreshold.ToString();
                Rect rectLine = list.GetRect(Text.LineHeight);
                Rect rectLeft = rectLine.LeftHalf().Rounded();
                Rect rectRight = rectLine.RightHalf().Rounded();
                Widgets.DrawHighlightIfMouseover(rectLine);
                TooltipHandler.TipRegion(rectLine, "MadSkills_DailyXPSaturationThresholdTip".Translate());
                TextAnchor anchorBuffer = Text.Anchor;
                Text.Anchor = TextAnchor.MiddleLeft;
                Widgets.Label(rectLeft, "MadSkills_DailyXPSaturationThresholdLabel".Translate());
                Text.Anchor = anchorBuffer;
                Widgets.TextFieldNumeric(rectRight, ref dailyXPSaturationThreshold, ref buffer, 0, 100000);
            }
            {
                string buffer = saturatedXPMultiplierPercentage.ToString();
                Rect rectLine = list.GetRect(Text.LineHeight);
                Rect rectLeft = rectLine.LeftHalf().Rounded();
                Rect rectRight = rectLine.RightHalf().Rounded();
                Rect rectPercent = rectRight.RightPartPixels(Text.LineHeight);
                rectRight = rectRight.LeftPartPixels(rectRight.width - Text.LineHeight);
                Widgets.DrawHighlightIfMouseover(rectLine);
                TooltipHandler.TipRegion(rectLine, "MadSkills_SaturatedXPMultiplierTip".Translate());
                TextAnchor anchorBuffer = Text.Anchor;
                Text.Anchor = TextAnchor.MiddleLeft;
                Widgets.Label(rectLeft, "MadSkills_SaturatedXPMultiplierLabel".Translate());
                Text.Anchor = anchorBuffer;
                Widgets.TextFieldNumeric(rectRight, ref saturatedXPMultiplierPercentage, ref buffer, 0, 10000);
                Widgets.Label(rectPercent, "%");
            }
            list.Gap();
            {
                string buffer = retentionHours.ToString();
                Rect rectLine = list.GetRect(Text.LineHeight);
                Rect rectLeft = rectLine.LeftHalf().Rounded();
                Rect rectRight = rectLine.RightHalf().Rounded();
                Widgets.DrawHighlightIfMouseover(rectLine);
                TooltipHandler.TipRegion(rectLine, "MadSkills_RetentionHoursTip".Translate());
                TextAnchor anchorBuffer = Text.Anchor;
                Text.Anchor = TextAnchor.MiddleLeft;
                Widgets.Label(rectLeft, "MadSkills_RetentionHoursLabel".Translate());
                Text.Anchor = anchorBuffer;
                Widgets.TextFieldNumeric(rectRight, ref retentionHours, ref buffer, 0, 100000);
            }
            list.Gap();
            {
                string buffer = experienceMultiplierPercentage.ToString();
                Rect rectLine = list.GetRect(Text.LineHeight);
                Rect rectLeft = rectLine.LeftHalf().Rounded();
                Rect rectRight = rectLine.RightHalf().Rounded();
                Rect rectPercent = rectRight.RightPartPixels(Text.LineHeight);
                rectRight = rectRight.LeftPartPixels(rectRight.width - Text.LineHeight);
                Widgets.DrawHighlightIfMouseover(rectLine);
                TooltipHandler.TipRegion(rectLine, "MadSkills_ExperienceMultiplierTip".Translate());
                TextAnchor anchorBuffer = Text.Anchor;
                Text.Anchor = TextAnchor.MiddleLeft;
                Widgets.Label(rectLeft, "MadSkills_ExperienceMultiplierLabel".Translate());
                Text.Anchor = anchorBuffer;
                Widgets.TextFieldNumeric(rectRight, ref experienceMultiplierPercentage, ref buffer, 1, 100);
                Widgets.Label(rectPercent, "%");
            }
            list.Gap();
            {
                string buffer = overlimitXPMultiplier.ToString();
                Rect rectLine = list.GetRect(Text.LineHeight);
                Rect rectLeft = rectLine.LeftHalf().Rounded();
                Rect rectRight = rectLine.RightHalf().Rounded();
                Widgets.DrawHighlightIfMouseover(rectLine);
                TooltipHandler.TipRegion(rectLine, "MadSkills_OverlimitMultiplierTip".Translate());
                TextAnchor anchorBuffer = Text.Anchor;
                Text.Anchor = TextAnchor.MiddleLeft;
                Widgets.Label(rectLeft, "MadSkills_OverlimitMultiplierLabel".Translate());
                Text.Anchor = anchorBuffer;
                Widgets.TextFieldNumeric(rectRight, ref overlimitXPMultiplier, ref buffer, 0, 1);
            }
            list.End();
        }
    }
}
