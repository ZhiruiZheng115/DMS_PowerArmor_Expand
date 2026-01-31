using HarmonyLib;
using RimWorld.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace DMS_PowerArmor_Expand
{
    public class IgnoreAccuracyMaluses : DefModExtension
    { }
    [HarmonyPatch(typeof(ShotReport))]
    internal class Patch_ShotReport
    {
        [HarmonyPatch(nameof(ShotReport.HitReportFor))]
        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> list = instructions.ToList();
            MethodInfo methodInfo = AccessTools.Method(typeof(Patch_ShotReport), nameof(Patch_ShotReport.IgnoreAccuracyMaluses_Apparel));
            List<CodeInstruction> insertCode = new List<CodeInstruction>
            {
                new CodeInstruction(OpCodes.Ldarg_0),
                new CodeInstruction(OpCodes.Call, methodInfo),
                new CodeInstruction(OpCodes.Ldloc_2),
                new CodeInstruction(OpCodes.Or),
                new CodeInstruction(OpCodes.Stloc_2),
            };
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].opcode == OpCodes.Stloc_2)
                {
                    list.InsertRange(i + 1, insertCode);
                    break;
                }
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
