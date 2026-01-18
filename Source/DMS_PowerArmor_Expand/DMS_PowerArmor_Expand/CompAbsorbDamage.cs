using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
using static Verse.DamageWorker;

namespace DMS_PowerArmor_Expand
{
    public class CompProperties_AbsorbDamage : CompProperties_ApparelReloadable
    {
        public ThingStyleDef? styleDef;
        public CompProperties_AbsorbDamage()
        {
            compClass = typeof(CompAbsorbDamage);
        }
        public override IEnumerable<string> ConfigErrors(ThingDef parentDef)
        {
            foreach(var s in base.ConfigErrors(parentDef)) yield return s;
            if (!parentDef.HasAssignableCompFrom(typeof(CompStyleable)) && styleDef != null)
            {
                yield return parentDef.ToString() + "must have CompStyleable due to CompProperties_AbsorbDamage have styleDef";
            }

        }
    }
    public class CompAbsorbDamage : CompApparelReloadable
    {
        new public CompProperties_AbsorbDamage Props => (CompProperties_AbsorbDamage)props;
        private CompStyleable compStyleable = null!;
        public CompStyleable CompStyleable
        {
            get
            {
                if (compStyleable == null)
                {
                    this.compStyleable = this.parent.GetComp<CompStyleable>();
                }
                return compStyleable;
            }
        }
        //public override void PostPreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
        //{
        //    absorbed = false;
        //    if (CanBeUsed(out var _) && dinfo.Def.ExternalViolenceFor(Wearer))
        //    {
        //        absorbed = true;
        //        EffecterDef effecterDef = (dinfo.Def.canUseDeflectMetalEffect ? ((dinfo.Def != DamageDefOf.Bullet) ? EffecterDefOf.Deflect_Metal : EffecterDefOf.Deflect_Metal_Bullet) : ((dinfo.Def != DamageDefOf.Bullet) ? EffecterDefOf.Deflect_General : EffecterDefOf.Deflect_General_Bullet));
        //        Wearer.health.deflectionEffecter = effecterDef.Spawn();
        //        UsedOnce();
        //    }
        //}
        public override void PostPostMake()
        {
            //SetGraphicDirty();
        }
        public override void UsedOnce()
        {
            base.UsedOnce();
            SetGraphicDirty();
        }
        public void SetGraphicDirty()
        {
            if (Props.styleDef == null) { return; }
            if (CanBeUsed(out var _))
            {
                CompStyleable.styleDef = Props.styleDef;
                Wearer?.Drawer.renderer.renderTree.SetDirty();
            }
            else 
            {
                CompStyleable.styleDef = null;
                Wearer?.Drawer.renderer.renderTree.SetDirty();
            }
        }
    }
}
