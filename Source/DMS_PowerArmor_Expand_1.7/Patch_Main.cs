using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace DMS_PowerArmor_Expand
{
    [StaticConstructorOnStartup]
    public static class Patch_Main
    {
        static Harmony harmony;
        static Patch_Main()
        {
            harmony = new Harmony("Azzy.DMS_PowerArmor_Expand");
            // 1.7 / Harmony 2.4: automatic assembly detection is deprecated; pass it explicitly.
            harmony.PatchAll(typeof(Patch_Main).Assembly);
        }
    }
}
