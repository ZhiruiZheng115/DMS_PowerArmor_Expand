using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace DMS_PowerArmor_Expand
{
    public class CompProperties_ShieldNumber : CompProperties_Shield
    {
        public float maxDamageCanAbsorb = 30;
        public CompProperties_ShieldNumber()
        {
            compClass = typeof(CompShield_Number);
        }

        public override IEnumerable<StatDrawEntry> SpecialDisplayStats(StatRequest req)
        {
            IEnumerable<StatDrawEntry> baseStats = base.SpecialDisplayStats(req);
            if (baseStats != null)
            {
                foreach (StatDrawEntry item in baseStats)
                {
                    yield return item;
                }
            }
            yield return new StatDrawEntry(
                StatCategoryDefOf.Apparel,
                "DMS_ShieldThreshold".Translate(),
                maxDamageCanAbsorb.ToString(),
                "DMS_ShieldThresholdDesc".Translate(),
                1
            );
        }
    }

    /// <summary>
    /// 1.7: bubble drawing is left to the base CompShield. RimWorld 1.7 moved the shield
    /// bubble to Waylith's DrawPropertyBlock, so the old custom MaterialPropertyBlock tint
    /// cannot be reproduced without referencing the engine assembly; the base draw already
    /// handles apparel/built-in shields and the ShouldDisplay gating.
    /// </summary>
    [StaticConstructorOnStartup]
    public class CompShield_Number : CompShield
    {
        public new CompProperties_ShieldNumber Props => (CompProperties_ShieldNumber)props;
        private MethodInfo Break_Mi = AccessTools.Method(typeof(CompShield), "Break");
        private MethodInfo AbsorbedDamage_Mi = AccessTools.Method(typeof(CompShield), "AbsorbedDamage");

        public override void PostPreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
        {
            absorbed = false;
            if (ShieldState != ShieldState.Active || PawnOwner == null)
            {
                return;
            }
            if (dinfo.Def == DamageDefOf.EMP || dinfo.Amount > Props.maxDamageCanAbsorb)
            {
                energy = 0f;
                Break_Mi.Invoke(this, new object[] { });
            }
            else if (!dinfo.Def.ignoreShields && (dinfo.Def.isRanged || dinfo.Def.isExplosive))
            {
                energy -= Props.energyLossPerDamage;
                if (energy < 0f)
                {
                    Break_Mi.Invoke(this, new object[] { });
                }
                else
                {
                    AbsorbedDamage_Mi.Invoke(this, new object[] { dinfo });
                }
                absorbed = true;
            }
        }

        private IEnumerable<Gizmo> GetGizmos()
        {
            if ((PawnOwner.Faction == Faction.OfPlayer || (parent is Pawn pawn && pawn.RaceProps.IsMechanoid)) && Find.Selector.SingleSelectedThing == PawnOwner)
            {
                Gizmo_EnergyShieldStatus_Number gizmo_EnergyShieldStatus = new Gizmo_EnergyShieldStatus_Number();
                gizmo_EnergyShieldStatus.shield = this;
                yield return gizmo_EnergyShieldStatus;
            }
        }

        public override IEnumerable<Gizmo> CompGetWornGizmosExtra()
        {
            foreach (Gizmo gizmo in base.CompGetWornGizmosExtra())
            {
                yield return gizmo;
            }
            if (IsApparel)
            {
                foreach (Gizmo gizmo in GetGizmos())
                {
                    yield return gizmo;
                }
            }
            if (!DebugSettings.ShowDevGizmos)
            {
                yield break;
            }
            Command_Action command_Action = new Command_Action();
            command_Action.defaultLabel = "DEV: Break";
            command_Action.action = delegate { Break_Mi.Invoke(this, new object[] { }); };
            yield return command_Action;
            if (ticksToReset > 0)
            {
                Command_Action command_Action2 = new Command_Action();
                command_Action2.defaultLabel = "DEV: Clear reset";
                command_Action2.action = delegate
                {
                    ticksToReset = 0;
                };
                yield return command_Action2;
            }
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo gizmo in base.CompGetGizmosExtra())
            {
                yield return gizmo;
            }
            if (IsApparel)
            {
                yield break;
            }
            foreach (Gizmo gizmo in GetGizmos())
            {
                yield return gizmo;
            }
        }
    }

    [StaticConstructorOnStartup]
    public class Gizmo_EnergyShieldStatus_Number : Gizmo
    {
        public CompShield? shield;

        private static readonly Texture2D FullShieldBarTex = SolidColorMaterials.NewSolidColorTexture(new Color(0.875f, 0.875f, 0.875f));

        private static readonly Texture2D EmptyShieldBarTex = SolidColorMaterials.NewSolidColorTexture(new Color(0.2f, 0.2f, 0.2f));
        private static FieldInfo ticksToReset_Fi = AccessTools.Field(typeof(CompShield), "ticksToReset");
        public Gizmo_EnergyShieldStatus_Number()
        {
            Order = -100f;
        }

        public override float GetWidth(float maxWidth)
        {
            return 140f;
        }

        public override GizmoResult GizmoOnGUI(Vector2 topLeft, float maxWidth, GizmoRenderParms parms)
        {
            if (shield == null) return new GizmoResult(GizmoState.Clear);
            Rect rect = new Rect(topLeft.x, topLeft.y, GetWidth(maxWidth), 75f);
            Rect rect2 = rect.ContractedBy(6f);
            Widgets.DrawWindowBackground(rect);
            Rect rect3 = rect2;
            rect3.height = rect.height / 2f;
            Text.Font = GameFont.Tiny;
            Widgets.Label(rect3, shield.IsApparel ? shield.parent.LabelCap : "ShieldInbuilt".Translate().Resolve());
            Rect rect4 = rect2;
            rect4.yMin = rect2.y + rect2.height / 2f;
            float fillPercent = 1 - shield.Energy / Mathf.Max(1f, shield.parent.GetStatValue(StatDefOf.EnergyShieldEnergyMax));
            GUI.DrawTexture(rect4, EmptyShieldBarTex);
            Widgets.FillableBar(rect4.ContractedBy(3f), fillPercent, FullShieldBarTex, BaseContent.ClearTex, doBorder: false);

            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.MiddleCenter;
            if (shield.ShieldState == ShieldState.Resetting)
            {
                Widgets.Label(rect4, "PeriodSeconds".Translate(((int)ticksToReset_Fi.GetValue(shield) / GenTicks.TicksPerRealSecond).ToString("F0")).ToString().Colorize(new Color(0.257f, 0.257f, 0.257f)));
            }
            Text.Anchor = TextAnchor.UpperLeft;
            TooltipHandler.TipRegion(rect2, "DMS_PowerArmor_Expand_ShieldPersonalTip".Translate());
            return new GizmoResult(GizmoState.Clear);
        }
    }
}
