using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace DMS_PowerArmor_Expand
{
    public class HediffCompProperties_ForceVisible : HediffCompProperties
    {
        public float enemyCheckRange;
        public float EnemyCheckRangeSqr => enemyCheckRange * enemyCheckRange;
        public int reinvisibleTicks;
        public HediffCompProperties_ForceVisible()
        {
            compClass = typeof(HediffComp_ForceVisible);
        }
    }
    public class HediffComp_ForceVisible : HediffComp
    {
        public HediffCompProperties_ForceVisible Props => (HediffCompProperties_ForceVisible)props;
        private HediffComp_Invisibility? invisibility;
        public HediffComp_Invisibility Invisibility
        {
            get 
            {
                if(invisibility == null) invisibility = parent.GetComp<HediffComp_Invisibility>(); 
                return invisibility;
            }
        }
        
        public override string CompTipStringExtra
        {
            get
            {
                return "DMS_CamouflageDetectionRange".Translate() + ": " + Props.enemyCheckRange.ToString("F1");
            }
        }
        
        public static int lastUpdateTick;
        private static List<Pawn> pawns = new List<Pawn>();
        private static List<Pawn> GetCandidate
        {
            get 
            {
                if(Math.Abs(Find.TickManager.TicksGame - lastUpdateTick) > 60)
                {
                    lastUpdateTick = Find.TickManager.TicksGame;
                    pawns.Clear();
                    pawns.AddRange(Find.Maps.SelectMany(m => m.mapPawns.AllPawnsSpawned));
                    pawns.RemoveAll(p => p.Faction == Faction.OfPlayer);
                }
                return pawns;
            }
        }
        public override void CompPostTick(ref float severityAdjustment)
        {
            if (Find.TickManager.TicksGame - Pawn.mindState.lastBecameVisibleTick > Props.reinvisibleTicks)
            {
                Invisibility.BecomeInvisible();
            }
        }
        public override void Notify_PawnUsedVerb(Verb verb, LocalTargetInfo target)
        {
            if (GetCandidate.Any(p => p.Map == Pawn.Map && p.Position.DistanceToSquared(Pawn.Position) < Props.EnemyCheckRangeSqr))
            {
                Invisibility.BecomeVisible();
                Pawn.mindState.lastBecameVisibleTick = int.MaxValue;
                verb.castCompleteCallback = () =>
                {
                    Pawn.mindState.lastBecameVisibleTick = Find.TickManager.TicksGame;
                };
            }
        }
    }
}
