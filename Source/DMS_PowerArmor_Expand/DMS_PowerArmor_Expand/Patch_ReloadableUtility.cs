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
    [HarmonyPatch(typeof(ReloadableUtility))]
    internal class Patch_ReloadableUtility
    {
        [HarmonyPatch(nameof(ReloadableUtility.FindSomeReloadableComponent))]
        [HarmonyPostfix]
        private static void Postfix_FindSomeReloadableComponent(Pawn pawn, bool allowForcedReload, ref IReloadableComp? __result)
        {
            if (__result == null)
            {
                if (pawn.apparel != null)
                {
                    foreach (Apparel item in pawn.apparel.WornApparel)
                    {
                        CompApparelAbilityReloadable compApparelReloadable = item.TryGetComp<CompApparelAbilityReloadable>();
                        if (compApparelReloadable != null && compApparelReloadable.NeedsReload(allowForcedReload))
                        {
                            __result = compApparelReloadable;
                        }
                    }
                }
            }
        }
    }
}
