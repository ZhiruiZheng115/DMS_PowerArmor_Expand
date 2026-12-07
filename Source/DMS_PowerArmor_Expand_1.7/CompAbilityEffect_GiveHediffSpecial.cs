using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace DMS_PowerArmor_Expand
{
    public class CompAbilityEffect_GiveHediffSpecial : CompAbilityEffect_GiveHediff
    {
        public override bool GizmoDisabled(out string reason)
        {
            reason = string.Empty;
            if (parent.pawn.health.hediffSet.HasHediff(Props.hediffDef))
            {
                reason = "DPE_HasSameHediff".Translate();
                return true;
            }
            return false;
        }
    }
}
