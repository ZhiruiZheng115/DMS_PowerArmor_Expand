using Fortified;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;
using static HarmonyLib.Code;
using static RimWorld.MechClusterSketch;

namespace DMS_PowerArmor_Expand
{
    [StaticConstructorOnStartup]
    public class CompCommandRelayApparel : ThingComp
    {
        public static Texture2D icon = ContentFinder<Texture2D>.Get("UI/Ability/RangeFinder");
        private ThingComp? thingComp;
        public Pawn Wearer => ((Apparel)parent).Wearer;
        public override void Notify_Equipped(Pawn pawn)
        {
            // 如果穿戴者本身是机械师，直接返回（机械师不需要中继）
            if (MechanitorUtility.IsMechanitor(pawn))
            {
                return;
            }
            if (thingComp == null && !pawn.HasComp<CompCommandRelay>())
            {
                thingComp = (ThingComp)Activator.CreateInstance(typeof(CompCommandRelay));
                thingComp.parent = pawn;
                pawn.AllComps.Add(thingComp);
                thingComp.Initialize(props);
            }
        }
        public override void Notify_Unequipped(Pawn pawn)
        {
            Pawn overseer = pawn.GetOverseer();
            if (overseer != null && overseer.RaceProps.Humanlike && MechanitorUtility.IsMechanitor(overseer))
            {
                overseer.relations.TryRemoveDirectRelation(PawnRelationDefOf.Overseer, pawn);
            }
            
            if (thingComp != null && thingComp.parent == pawn)
            {
                pawn.AllComps.Remove(thingComp);
                thingComp = null;
            }
        }
        public override void PostExposeData()
        {
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (parent is Apparel apparel && apparel.Wearer != null)
                {
                    Notify_Equipped(apparel.Wearer);
                }
            }
        }
        public override IEnumerable<Gizmo> CompGetWornGizmosExtra()
        {
            Command_Action command_Action = new Command_Action();
            command_Action.defaultLabel = "DMS_PowerArmor_Expand_CommandRelayApparel".Translate() + "...";
            command_Action.defaultDesc = "DMS_PowerArmor_Expand_CommandRelayApparelDesc".Translate();
            command_Action.onHover = (Action)Delegate.Combine(command_Action.onHover, (Action)delegate
            {
                Pawn pawn = Wearer.GetOverseer();
                if (pawn != null && pawn.MapHeld == Wearer.MapHeld)
                {
                    GenDraw.DrawLineBetween(Wearer.DrawPos, pawn.DrawPos);
                }
            });
            // 如果穿戴者本身是机械师，禁用按钮（机械师不需要中继）
            if (MechanitorUtility.IsMechanitor(Wearer))
            {
                command_Action.Disabled = true;
                command_Action.disabledReason = "DMS_PowerArmor_Expand_WearerIsMechanitor".Translate();
            }
            else
            {
                // 检查地图上是否有其他机械师可供中继
                bool flag = false;
                foreach (Pawn item in Wearer.Map.mapPawns.AllPawnsSpawned)
                {
                    if (MechanitorUtility.IsMechanitor(item))
                    {
                        flag = true;
                        break;
                    }
                }
                command_Action.Disabled = !flag;
            }
            command_Action.icon = icon;
            command_Action.action = (Action)Delegate.Combine(command_Action.action, (Action)delegate
            {
                List<FloatMenuOption> list = new List<FloatMenuOption>();
                foreach (Pawn pawn in Wearer.Map.mapPawns.AllPawnsSpawned)
                {
                    if (MechanitorUtility.IsMechanitor(pawn) && pawn != Wearer)
                    {
                        string text = pawn.Name.ToStringFull;
                        list.Add(new FloatMenuOption(text, delegate
                        {
                            Wearer.GetOverseer()?.relations.RemoveDirectRelation(PawnRelationDefOf.Overseer, Wearer);
                            pawn.relations.AddDirectRelation(PawnRelationDefOf.Overseer, Wearer);
                        }));
                    }
                }
                Find.WindowStack.Add(new FloatMenu(list));
            });
            yield return command_Action;
        }
    }
}
