using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Verse;

namespace RTMadSkills
{
    // VEF gene skip check
    // VFE - Empire title skip check
    [HarmonyPriority(Priority.HigherThanNormal)] // 500
    [HarmonyAfter("OskarPotocki.VFECore", "VFEEmpire.Mod")] 
    [HarmonyPatch(typeof(SkillRecord))]
    [HarmonyPatch("Interval")]
    internal static class Patch_SkillRecordInterval
    {
        private static bool Prefix(SkillRecord __instance)
        {
            if (!__instance.Pawn.IsColonist) return true;
            if (ModSettings.sleepStopDecaying && !__instance.Pawn.Awake())
            {
                return false;
            }
            if (ModSettings.retentionHours > 0f
                && __instance.LastLearntTick() + ModSettings.retentionHours * 2500 > Find.TickManager.TicksGame)
            {
                return false;
            }
            if (!ModSettings.disableDegrade || __instance.XpProgressPercent > 0.1f)
            {
                // levelInt, not GetLevel(): GetLevel clamps to 20, which would hide any level gained
                // through mods that raise the level cap. Vanilla Interval() switches on levelInt too.
                float xpToLearn = DecayPerInterval(__instance.levelInt) * ModSettings.decayMultiplier;
                xpToLearn *= Compatible.ExtraFactor(__instance);
                if (xpToLearn != 0.0f)
                {
                    __instance.Learn(xpToLearn, false);
                }
            }
            return false;
        }

        // Vanilla decay per interval for levels 10..19. Level 20 stays at vanilla 12; above that the
        // player-configured recurrence applies:
        //   margin(20) = overLimitMargin, margin(n+1) = margin(n) + overLimitMarginIncrement
        //   decay(20)  = 12,            decay(n+1)  = decay(n) + margin(n)
        // which closes to decay(n) = 12 + margin*(n-20) + inc*(n-20)*(n-21)/2.
        // Also used by the settings window to preview the curve, hence internal.
        internal static float DecayPerInterval(int level)
        {
            switch (level)
            {
                case 10: return -0.1f;
                case 11: return -0.2f;
                case 12: return -0.4f;
                case 13: return -0.6f;
                case 14: return -1.0f;
                case 15: return -1.8f;
                case 16: return -2.8f;
                case 17: return -4.0f;
                case 18: return -6.0f;
                case 19: return -8.0f;
                case 20: return -12.0f;
            }
            if (level < 10)
            {
                return 0f;
            }
            int above = level - 20;
            float decay = 12
                + ModSettings.overLimitMargin * above
                + ModSettings.overLimitMarginIncrement * above * (above - 1) * 0.5f;
            return -decay;
        }
    }

    [HarmonyPatch(typeof(SkillRecord))]
    [HarmonyPatch("LearnRateFactor")]
    internal static class Patch_SkillRecordLearnRateFactor
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var _instructions = instructions.MethodReplacer(
                AccessTools.Property(typeof(SkillRecord), nameof(SkillRecord.LearningSaturatedToday)).GetGetMethod(),
                AccessTools.Method(typeof(Patch_SkillRecordLearnRateFactor), nameof(Patch_SkillRecordLearnRateFactor.LearningSaturatedToday))
            );
            var patched = false;
            foreach (var instruction in _instructions)
            {
                if (!patched && instruction.opcode == OpCodes.Ldc_R4 && System.Convert.ToSingle(instruction.operand) == 0.2f)
                {
                    patched = true;
                    yield return new CodeInstruction(OpCodes.Ldsfld, AccessTools.Field(typeof(ModSettings), nameof(ModSettings.saturatedXPMultiplier)));
                    continue;
                }
                yield return instruction;
            }
        }

        private static bool LearningSaturatedToday(SkillRecord instance)
        {
            return instance.xpSinceMidnight > ModSettings.dailyXPSaturationThreshold;
        }
    }

    [HarmonyPatch(typeof(SkillRecord))]
    [HarmonyPatch("LearningSaturatedToday", MethodType.Getter)]
    internal static class Patch_SkillRecordLearningSaturatedToday
    {
        private static bool Prefix(SkillRecord __instance, ref bool __result)
        {
            __result = __instance.xpSinceMidnight > ModSettings.dailyXPSaturationThreshold;
            return false;
        }
    }
}