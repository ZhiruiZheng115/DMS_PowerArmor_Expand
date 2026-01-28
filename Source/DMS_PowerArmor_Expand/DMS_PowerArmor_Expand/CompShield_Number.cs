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
using static HarmonyLib.Code;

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
                1000
            );
        }
    }
    [StaticConstructorOnStartup]
    public class CompShield_Number : CompShield
    {
        private static readonly MaterialPropertyBlock MatPropertyBlock = new MaterialPropertyBlock();
        public new CompProperties_ShieldNumber Props => (CompProperties_ShieldNumber)props;
        private static FieldInfo lastAbsorbDamageTick_Fi = AccessTools.Field(typeof(CompShield), "lastAbsorbDamageTick");
        public int lastAbsorbDamageTick => (int)lastAbsorbDamageTick_Fi.GetValue(this);
        private static FieldInfo impactAngleVect_Fi = AccessTools.Field(typeof(CompShield), "impactAngleVect");
        public Vector3 impactAngleVect => (Vector3)impactAngleVect_Fi.GetValue(this);
        private static FieldInfo BubbleMat_Fi = AccessTools.Field(typeof(CompShield), "BubbleMat");
        public Material BubbleMat => (Material)BubbleMat_Fi.GetValue(this);
        private MethodInfo Break_Mi = AccessTools.Method(typeof(CompShield), "Break");
        private MethodInfo AbsorbedDamage_Mi = AccessTools.Method(typeof(CompShield), "AbsorbedDamage");
        //public new bool ShouldDisplay => GetCurrentAlpha() > 0;
        public float GetCurrentAlpha()
        {
            int num = Find.TickManager.TicksGame - lastAbsorbDamageTick;
            return Mathf.Clamp01(1f - (float)num / 40f);
        }
        public override void CompDrawWornExtras()
        {
            if (IsApparel)
            {
                Draw();
            }
        }
        public override void PostDraw()
        {
            if (!IsApparel)
            {
                Draw();
            }
        }
        private void Draw()
        {
            float alpha = GetCurrentAlpha();
            if (ShieldState == ShieldState.Active && alpha > 0)
            {
                Color value = Color.white;
                value.a *= alpha;
                MatPropertyBlock.SetColor(ShaderPropertyIDs.Color, value);
                float num = Mathf.Lerp(Props.minDrawSize, Props.maxDrawSize, energy);
                Vector3 drawPos = PawnOwner.Drawer.DrawPos;
                drawPos.y = AltitudeLayer.MoteOverhead.AltitudeFor();
                int num2 = Find.TickManager.TicksGame - lastAbsorbDamageTick;
                if (num2 < 8)
                {
                    float num3 = (float)(8 - num2) / 8f * 0.05f;
                    drawPos += impactAngleVect * num3;
                    num -= num3;
                }
                float angle = Rand.Range(0, 360);
                Vector3 s = new Vector3(num, 1f, num);
                Matrix4x4 matrix = default(Matrix4x4);
                matrix.SetTRS(drawPos, Quaternion.AngleAxis(angle, Vector3.up), s);
                Graphics.DrawMesh(MeshPool.plane10, matrix, BubbleMat, 0, null, 0, MatPropertyBlock);
            }
        }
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
            if(shield == null) return new GizmoResult(GizmoState.Clear);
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
            //if (shield.ShieldState == ShieldState.Active)
            //{
            //    Widgets.Label(rect4, (shield.parent.GetStatValue(StatDefOf.EnergyShieldEnergyMax) - shield.Energy).ToString("F0") + " / " + (shield.parent.GetStatValue(StatDefOf.EnergyShieldEnergyMax)).ToString("F0"));
            //}
            //else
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
