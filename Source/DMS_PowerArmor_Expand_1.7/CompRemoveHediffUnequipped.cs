using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;

namespace DMS_PowerArmor_Expand
{
    public class CompProperties_RemoveHediffUnequipped : CompProperties
    {
        public HediffDef hediffDef = null!;
        public CompProperties_RemoveHediffUnequipped()
        {
            compClass = typeof(CompRemoveHediffUnequipped);
        }
    }
    public class CompRemoveHediffUnequipped : ThingComp
    {
        public CompProperties_RemoveHediffUnequipped Props => (CompProperties_RemoveHediffUnequipped)props;
        public override void Notify_Unequipped(Pawn pawn)
        {
            if (pawn.health.hediffSet.TryGetHediff(Props.hediffDef, out Hediff hediff))
            {
                pawn.health.RemoveHediff(hediff);
            }
        }
    }
}
