using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace DMS_PowerArmor_Expand
{
    public class StatLimit_Apparel : DefModExtension
    {
        public List<StatModifier> equippedStatModifier = new List<StatModifier>();
    }
    public class StatPart_SetMaxByApparel : StatPart
    {
        public override void TransformValue(StatRequest req, ref float val)
        {
            if (req.HasThing && ActiveFor(req.Thing))
            {
                float? limit = GetLimit(req.Thing);
                if (limit.HasValue)
                {
                    val = MathF.Min(val, limit.Value);
                }
            }
        }

        public override string? ExplanationPart(StatRequest req)
        {
            if(req.HasThing && ActiveFor(req.Thing))
            {
                float? limit = GetLimit(req.Thing);
                if (limit.HasValue)
                {
                    return "DMS_PowerArmor_Expand_StatLimit_Apparel".Translate(limit.Value.ToString("F2").Named("Limit"));
                }
            }
            return null;
        }
        private bool ActiveFor(Thing t)
        {
            if (t is Pawn pawn)
            {
                return pawn.apparel != null;
            }
            return false;
        }
        private float? GetLimit(Thing t)
        {
            return (from apparel in ((Pawn)t).apparel.WornApparel
                    let modext = apparel.def.GetModExtension<StatLimit_Apparel>()
                    select modext).Min(ext => ext?.equippedStatModifier.FirstOrDefault(sm => sm.stat == parentStat)?.value);
        }
    }
}
