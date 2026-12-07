using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace DMS_PowerArmor_Expand
{
    public class HediffCompProperties_GiveThoughtWhenDisappear : HediffCompProperties
    {
        public ThoughtDef? thoughtDef;
        public HediffCompProperties_GiveThoughtWhenDisappear()
        {
            compClass = typeof(HediffComp_GiveThoughtWhenDisappear);
        }
    }
    public class HediffComp_GiveThoughtWhenDisappear : HediffComp
    {
        public HediffCompProperties_GiveThoughtWhenDisappear Props => (HediffCompProperties_GiveThoughtWhenDisappear)props;
        public override void CompPostPostRemoved()
        {
            MemoryThoughtHandler? memory = Pawn.needs.mood?.thoughts.memories;
            if (memory != null && Props.thoughtDef != null)
            {
                memory.TryGainMemory(Props.thoughtDef);
            }
        }
    }
}
