using RimWorld;
using RimWorld.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace DMS_PowerArmor_Expand
{
    public class CompProperties_ApparelAbilityReloadable : CompProperties_ApparelReloadable
    {
        public CompProperties_ApparelAbilityReloadable()
        {
            compClass = typeof(CompApparelAbilityReloadable);
        }
        public override IEnumerable<string> ConfigErrors(ThingDef parentDef)
        {
            foreach (var s in base.ConfigErrors(parentDef))
            {
                yield return s;
            }
            if (parentDef.apparel.abilities.Count != 1)
            {
                yield return parentDef.ToString() + " must have one ability with CompApparelAbilityReloadable";
            }
        }
    }
    public class CompApparelAbilityReloadable : CompApparelReloadable, IReloadableComp, ICompWithCharges
    {
        public Ability? AbilityForReading => apparel.AllAbilitiesForReading?.FirstOrDefault();
        public Apparel apparel => (Apparel)parent;
        private int replenishInTicks = -1;
        Thing IReloadableComp.ReloadableThing => parent;

        ThingDef IReloadableComp.AmmoDef => Props.ammoDef;

        int IReloadableComp.BaseReloadTicks => Props.baseReloadTicks;

        int IReloadableComp.MaxCharges => Props.maxCharges;

        string IReloadableComp.LabelRemaining => $"{RemainingCharges} / {MaxCharges}";

        new public int RemainingCharges
        {
            get => AbilityForReading?.RemainingCharges ?? 0;
            set
            {
                if (AbilityForReading != null)
                    AbilityForReading.RemainingCharges = value;
            }
        }

        int ICompWithCharges.RemainingCharges => RemainingCharges;

        bool ICompWithCharges.CanBeUsed(out string? reason)
        {
            reason = null;
            if (AbilityForReading == null)
            {
                return false;
            }
            if (RemainingCharges <= 0)
            {
                reason = DisabledReason(MinAmmoNeeded(allowForcedReload: false), MaxAmmoNeeded(allowForcedReload: false));
                return false;
            }
            return true;
        }

        string? IReloadableComp.DisabledReason(int minNeeded, int maxNeeded)
        {

            if (AbilityForReading == null)
            {
                return null;
            }
            if (Props.replenishAfterCooldown)
            {
                return "CommandReload_Cooldown".Translate(Props.CooldownVerbArgument, replenishInTicks.ToStringTicksToPeriod().Named("TIME"));
            }
            if (Props.ammoDef == null)
            {
                return "CommandReload_NoCharges".Translate(Props.ChargeNounArgument);
            }
            return TranslatorFormattedStringExtensions.Translate(arg3: ((Props.ammoCountToRefill == 0) ? ((minNeeded == maxNeeded) ? minNeeded.ToString() : $"{minNeeded}-{maxNeeded}") : Props.ammoCountToRefill.ToString()).Named("COUNT"), key: "CommandReload_NoAmmo", arg1: Props.ChargeNounArgument, arg2: NamedArgumentUtility.Named(Props.ammoDef, "AMMO"));
        }
        int IReloadableComp.MaxAmmoAmount()
        {
            if (AbilityForReading == null)
            {
                return 0;
            }
            if (Props.ammoDef == null)
            {
                return 0;
            }
            if (Props.ammoCountToRefill == 0)
            {
                return Props.ammoCountPerCharge * MaxCharges;
            }
            return Props.ammoCountToRefill;
        }

        int IReloadableComp.MaxAmmoNeeded(bool allowForcedReload)
        {
            if (!NeedsReload(allowForcedReload))
            {
                return 0;
            }
            if (Props.ammoCountToRefill != 0)
            {
                return Props.ammoCountToRefill;
            }
            return Props.ammoCountPerCharge * (MaxCharges - RemainingCharges);
        }

        int IReloadableComp.MinAmmoNeeded(bool allowForcedReload)
        {
            if (!NeedsReload(allowForcedReload))
            {
                return 0;
            }
            Log.Message(NeedsReload(allowForcedReload));
            if (Props.ammoCountToRefill != 0)
            {
                return Props.ammoCountToRefill;
            }
            return Props.ammoCountPerCharge;
        }

        bool IReloadableComp.NeedsReload(bool allowForcedReload)
        {
            if (AbilityForReading == null)
            {
                return false;
            }
            if (Props.ammoDef == null)
            {
                return false;
            }
            if (Props.ammoCountToRefill != 0)
            {
                if (!allowForcedReload)
                {
                    return RemainingCharges == 0;
                }
                return RemainingCharges != MaxCharges;
            }
            return RemainingCharges != MaxCharges;
        }

        new public bool NeedsReload(bool allowForcedReload)
        { 
            return ((IReloadableComp)this).NeedsReload(allowForcedReload);
        }

        void IReloadableComp.ReloadFrom(Thing ammo)
        {
            if (!NeedsReload(allowForcedReload: true))
            {
                return;
            }
            if (Props.ammoCountToRefill != 0)
            {
                if (ammo.stackCount < Props.ammoCountToRefill)
                {
                    return;
                }
                ammo.SplitOff(Props.ammoCountToRefill).Destroy();
                RemainingCharges = MaxCharges;
            }
            else
            {
                if (ammo.stackCount < Props.ammoCountPerCharge)
                {
                    return;
                }
                int num = Mathf.Clamp(ammo.stackCount / Props.ammoCountPerCharge, 0, MaxCharges - RemainingCharges);
                ammo.SplitOff(num * Props.ammoCountPerCharge).Destroy();
                RemainingCharges += num;
            }
            if (Props.soundReload != null)
            {
                Props.soundReload.PlayOneShot(new TargetInfo(parent.PositionHeld, parent.MapHeld));
            }
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref replenishInTicks, "replenishInTicks", -1);
        }

        public override void CompTick()
        {
            base.CompTick();
            if (Props.replenishAfterCooldown && base.RemainingCharges == 0)
            {
                if (replenishInTicks > 0)
                {
                    replenishInTicks--;
                }
                else
                {
                    remainingCharges = base.MaxCharges;
                }
            }
        }

        public override void PostPostMake()
        {
            base.PostPostMake();
            if (AbilityForReading != null)
            {
                AbilityForReading.maxCharges = MaxCharges;
                RemainingCharges = MaxCharges;
            }
        }
    }
}
