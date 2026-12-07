using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace DMS_PowerArmor_Expand
{
    public class HediffCompProperties_TailingMote : HediffCompProperties
    {
        public ThingDef mote = null!;
        public float scale = 1f;
        public HediffCompProperties_TailingMote()
        {
            compClass = typeof(HediffComp_TailingMote);
        }
    }
    internal class HediffComp_TailingMote : HediffComp
    {
        public MoteDualAttached? mote;
        public int lastGenMoteTick;
        public Vector3 lastPos;
        public HediffCompProperties_TailingMote Props => (HediffCompProperties_TailingMote)props;
        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);
            if (!parent.pawn.Spawned) { return; }
            if (Find.TickManager.TicksAbs - lastGenMoteTick > Props.mote.mote.solidTime.SecondsToTicks())
            {
                if ((lastPos - Pawn.DrawPos).sqrMagnitude <= 100)
                {
                    IntVec3 lastPosInt = lastPos.ToIntVec3();
                    Vector3 offsetLastPos = lastPos - lastPosInt.ToVector3Shifted();
                    IntVec3 drawPosInt = Pawn.DrawPos.ToIntVec3();
                    Vector3 offsetPawn = Pawn.DrawPos - drawPosInt.ToVector3Shifted();
                    mote?.UpdateTargets(new TargetInfo(lastPos.ToIntVec3(), Pawn.Map), new TargetInfo(drawPosInt, Pawn.Map), offsetLastPos, offsetPawn);
                    mote = MoteMaker.MakeInteractionOverlay(Props.mote, new TargetInfo(drawPosInt, Pawn.Map), Pawn, offsetPawn, Vector3.zero);
                    lastGenMoteTick = Find.TickManager.TicksAbs;
                }
                lastPos = Pawn.DrawPos;
            }
        }
    }
}
