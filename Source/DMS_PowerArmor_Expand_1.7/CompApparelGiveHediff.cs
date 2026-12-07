using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
namespace DMS_PowerArmor_Expand
{
    public class CompProperties_ApparelGiveHediff : CompProperties
    {
        [MustTranslate]
        public string? label;
        [MustTranslate]
        public string? description;
        public string? iconPath;
        public HediffDef? hediffDef;
        public int cooldownTicks;
        [MustTranslate]
        public string cooldownGerund = "on cooldown";
        public NamedArgument CooldownVerbArgument => cooldownGerund.CapitalizeFirst().Named("COOLDOWNGERUND");
        public TargetingParameters? targetingParameters;
        public Texture2D? gizmoTex;
        public CompProperties_ApparelGiveHediff()
        {
            compClass = typeof(CompApparelGiveHediff);
        }
    }
    public class CompApparelGiveHediff : ThingComp
    {
        private int cooldownInTicks;
        private Texture2D? gizmoTex;
        public Texture2D? GizmoTex
        {
            get 
            {
                if (gizmoTex == null)
                {
                    gizmoTex = Props.iconPath != null ? ContentFinder<Texture2D>.Get(Props.iconPath) : BaseContent.BadTex;
                }
                return gizmoTex;
            }
        }
        private CompApparelReloadable? compApparelReloadable;
        public CompApparelReloadable CompApparelReloadable
        {
            get
            {
                if (compApparelReloadable == null) compApparelReloadable = parent.GetComp<CompApparelReloadable>();
                return compApparelReloadable;
            }
        }
        public CompProperties_ApparelGiveHediff Props => (CompProperties_ApparelGiveHediff)props;
        public Pawn Wearer => ((Apparel)parent).Wearer;
        public override void CompTick()
        {
            if (cooldownInTicks > 0)
            {
                cooldownInTicks--;
            }
        }
        public override IEnumerable<Gizmo> CompGetWornGizmosExtra()
        {
            Command_Action command_Action = new Command_Action
            {
                defaultLabel = Props.label,
                defaultDesc = Props.description,
                icon = GizmoTex,
                activateSound = SoundDefOf.Tick_High,
                action = Notify_Used
            };
            if (!(CompApparelReloadable?.CanBeUsed(out var reason) ?? true))
            {
                command_Action.Disable(reason);
            }
            else if (cooldownInTicks > 0)
            {
                command_Action.Disable("CommandReload_Cooldown".Translate(Props.CooldownVerbArgument, cooldownInTicks.ToStringTicksToPeriod().Named("TIME")));
            }
            yield return command_Action;
            if (DebugSettings.ShowDevGizmos)
            {
                yield return new Command_Action
                {
                    defaultLabel = "DEV:cooldown",
                    action = delegate
                    {
                        cooldownInTicks = -1;
                    }
                };
                if (Props.targetingParameters != null && !Props.targetingParameters.CanTarget(Wearer))
                {
                    command_Action.Disable();
                }
            }
        }
        public virtual void Notify_Used()
        {
            Wearer.health.AddHediff(Props.hediffDef);
            //CompApparelReloadable?.UsedOnce();
            cooldownInTicks = Props.cooldownTicks;
        }
        public override void PostExposeData()
        {
            Scribe_Values.Look(ref cooldownInTicks, "CompApparelGiveHediff_CooldownInTicks", -1);
        }
    }
}
