using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace DMS_PowerArmor_Expand
{
    [HarmonyPatch(typeof(ArmorUtility))]
    internal class Patch_ArmorUtility
    {
        [HarmonyPatch("ApplyArmor")]
        [HarmonyPostfix]
        private static void Postfix_ApplyArmor(ref float damAmount, float armorPenetration, float armorRating, Thing armorThing, ref DamageDef damageDef, Pawn pawn, ref bool metalArmor)
        {
            if (damAmount > 0.001f)
            {
                CompAbsorbDamage comp  = armorThing.TryGetComp<CompAbsorbDamage>();
                if (comp != null)
                {
                    if (comp.CanBeUsed(out var _))
                    {
                        damAmount = 0;
                        comp.UsedOnce();
                    }
                }
            }
        }
    }
}
