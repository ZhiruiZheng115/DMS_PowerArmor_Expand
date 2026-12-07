using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS_PowerArmor_Expand
{
    [HarmonyPatch(typeof(CompApparelReloadable))]
    internal class Patch_CompApparelReloadable
    {
        [HarmonyPatch(nameof(CompApparelReloadable.ReloadFrom))]
        [HarmonyPostfix]
        private static void Postfix_ReloadFrom(CompApparelReloadable __instance)
        {
            if (__instance is CompAbsorbDamage comp)
            {
                comp.SetGraphicDirty();
            }
        }
    }
}
