using RoR2;
using SneedHooks;
using UnityEngine;

namespace RiskyMod.Items.DLC2
{
    public class BreachingFin
    {
        public static bool enabled = true;

        public BreachingFin()
        {
            if (!enabled) return;
            ItemsCore.ModifyItemDefActions += ModifyItem;

            if (SoftDependencies.LinearDamageLoaded)
            {
                KnockbackFinUtil.damageAddPerJuggle = 0f;
                SneedHooks.ModifyFinalDamage.ModifyFinalDamageActions += ModifyFinalDamage_Additive;
            }
            else
            {
                KnockbackFinUtil.damageAddPerJuggle = 0.15f;
            }
        }

        private void ModifyFinalDamage_Additive(ModifyFinalDamage.DamageModifierArgs damageModifierArgs, DamageInfo damageInfo, HealthComponent victim, CharacterBody victimBody)
        {
            int buffCount = victimBody.GetBuffCount(DLC2Content.Buffs.KnockUpHitEnemiesJuggleCount);
            if (buffCount > 0)
            {
                damageModifierArgs.damageMultAdd += Mathf.Max(1, buffCount) * 0.15f;
                if (!damageInfo.crit)
                {
                    damageInfo.damageColorIndex = DamageColorIndex.KnockBackHitEnemies;
                }
            }
        }

        private static void ModifyItem()
        {
            HG.ArrayUtils.ArrayAppend(ref ItemsCore.changedItemDescs, DLC2Content.Items.KnockBackHitEnemies);
        }
    }
}
