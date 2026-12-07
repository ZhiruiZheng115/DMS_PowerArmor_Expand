using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
using HarmonyLib;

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

            // 检查危险范围内是否有能看到射击者的敌人（添加视线检查）
            if (GetCandidate.Any(p => 
                p.Map == Pawn.Map && 
                p.Position.DistanceToSquared(Pawn.Position) < Props.EnemyCheckRangeSqr &&
                GenSight.LineOfSight(Pawn.Position, p.Position, Pawn.Map)))//木墙不会阻挡视线，南泰的小巧思
            {
                Invisibility.BecomeVisible();
                RefreshVisibleTimer(verb);
            }
            
        }

        private void RefreshVisibleTimer(Verb verb)
        {
            Pawn.mindState.lastBecameVisibleTick = Find.TickManager.TicksGame;
            Action originalCastCompleteCallback = verb.castCompleteCallback;
            verb.castCompleteCallback = () =>
            {
                originalCastCompleteCallback?.Invoke();
                Pawn.mindState.lastBecameVisibleTick = Find.TickManager.TicksGame;
            };
        }
    }
    

    // Patch：在选中隐身 Pawn 时显示危险射击范围圈
    [HarmonyPatch(typeof(Pawn), nameof(Pawn.DrawExtraSelectionOverlays))]
    public static class Patch_Pawn_DrawExtraSelectionOverlays
    {
        [HarmonyPostfix]
        public static void Postfix(Pawn __instance)
        {
            if (__instance?.Spawned != true || __instance.health?.hediffSet == null)
                return;
            
            // 检查是否有隐身 Hediff
            Hediff hediff = __instance.health.hediffSet.GetFirstHediffOfDef(HediffDef.Named("DMS_Hediff_ActiveCamouflage"));
            if (hediff == null)
                return;
            
            // 获取 ForceVisible Comp
            HediffComp_ForceVisible comp = hediff.TryGetComp<HediffComp_ForceVisible>();
            if (comp != null)
            {
                // 绘制黄色危险范围圈（enemyCheckRange 内攻击会破隐）
                GenDraw.DrawRadiusRing(__instance.Position, comp.Props.enemyCheckRange, UnityEngine.Color.yellow);
            }
        }
    }
}
