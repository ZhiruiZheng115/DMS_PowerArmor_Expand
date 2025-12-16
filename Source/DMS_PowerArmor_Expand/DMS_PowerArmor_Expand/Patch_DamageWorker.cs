using HarmonyLib;
using RimWorld;
using RimWorld.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace DMS_PowerArmor_Expand
{
    [HarmonyPatch(typeof(DamageWorker))]
    internal class Patch_DamageWorker
    {
        [HarmonyPatch("ExplosionDamageThing")]
        [HarmonyPrefix]
        private static bool Prefix_ExplosionDamageThing(Explosion explosion, Thing t, List<Thing> damagedThings, List<Thing> ignoredThings, IntVec3 cell, ref DamageWorker __instance)
        {
            if (t is Pawn p && __instance.def == DamageDefOf.Bullet)
            {
                if (Rand.Chance(p.GetStatValue(DMS_DefOf.DMS_Stat_ExplosionDodge))) 
                {
                    MoteMaker.ThrowText(p.DrawPos, p.Map, "DMS_ExplosionDodge".ToString());
                    return false; 
                }
            }
            return true;
        }
    }
}
