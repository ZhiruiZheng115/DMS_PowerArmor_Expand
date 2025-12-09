using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            harmony.PatchAll();
        }
    }
}
