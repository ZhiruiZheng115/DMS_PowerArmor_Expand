using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using Verse;

namespace DMS_PowerArmor_Expand
{
    public class IgnoreAccuracyMaluses : DefModExtension
    { }

    [HarmonyPatch(typeof(ShotReport))]
    internal class Patch_ShotReport
    {
        /// <summary>
        /// Vanilla computes `... && comp.IgnoreAccuracyMaluses`. Instead of guessing which
        /// local slot holds that bool (1.6 and 1.7 bodies differ), this ORs the apparel check
        /// into the value while it is still on the evaluation stack. Stack-neutral and local-
        /// index independent, so a body change cannot make it clobber an unrelated local.
        /// </summary>
        [HarmonyPatch(nameof(ShotReport.HitReportFor))]
        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
        {
            List<CodeInstruction> list = instructions.ToList();
            MethodInfo vanillaGetter = AccessTools.PropertyGetter(typeof(CompUniqueWeapon), "IgnoreAccuracyMaluses");
            MethodInfo ourCheck = AccessTools.Method(typeof(Patch_ShotReport), nameof(Patch_ShotReport.IgnoreAccuracyMaluses_Apparel));
            if (vanillaGetter == null || ourCheck == null)
            {
                Log.Warning("[DMS_PowerArmor_Expand] ShotReport transpiler: vanilla IgnoreAccuracyMaluses getter not found; accuracy-malus patch skipped.");
                return list;
            }

            int insertions = 0;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (!list[i].Calls(vanillaGetter))
                {
                    continue;
                }
                // Stack after the call: [bool]. OR in "wearer has IgnoreAccuracyMaluses apparel".
                list.InsertRange(i + 1, new List<CodeInstruction>
                {
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Call, ourCheck),
                    new CodeInstruction(OpCodes.Or),
                });
                insertions++;
            }
            if (insertions == 0)
            {
                Log.Warning("[DMS_PowerArmor_Expand] ShotReport transpiler: IgnoreAccuracyMaluses read not found in HitReportFor; patch skipped.");
            }
            return list;
        }

        public static bool IgnoreAccuracyMaluses_Apparel(Thing caster)
        {
            Pawn? pawn = caster as Pawn;
            if (pawn?.apparel?.WornApparel.Any(a => a.def.HasModExtension<IgnoreAccuracyMaluses>()) ?? false)
            {
                return true;
            }
            return false;
        }
    }
}
