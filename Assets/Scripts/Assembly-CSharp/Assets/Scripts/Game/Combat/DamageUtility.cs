using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Game.Combat
{
	public class DamageUtility
	{
		public const string enemyDamageSource = "Enemy";

		private static DamageContainer reuseDc = new DamageContainer(0f, "Enemy");

		public static DamageContainer GetPlayerDamage(Enemy enemy, Vector3 direction, DcFlags flags)
		{
			float damage = EnemyStats.GetDamage(enemy);
			float knockback = enemy.enemyData.GetKnockback();
			if (enemy.enemyData.isPoison)
			{
				MyPlayer.Instance.inventory.statusEffects.PoisonPlayer(6f);
			}
			return GetPlayerDamage(damage, knockback, direction, enemy, "Enemy", flags);
		}

		public static DamageContainer GetPlayerDamage(float damage, float knockback, Vector3 direction, Enemy enemy, string damageSource, DcFlags flags)
		{
			reuseDc.Reuse(0f, damageSource);
			reuseDc.flags = flags;
			reuseDc.enemy = enemy;
			reuseDc.knockback = knockback;
			reuseDc.direction = direction;
			float num = PlayerStats.GetStat(EStat.Armor);
			if ((flags & DcFlags.FinalBossDamage) != 0)
			{
				num *= 0.75f;
			}
			else if ((flags & DcFlags.BossDamage) != 0)
			{
				num *= 0.5f;
			}
			float num2 = ((flags & DcFlags.IgnoreArmor) != 0) ? 1f : (1f - num);
			float num3 = Mathf.Clamp(damage * num2, 1f, int.MaxValue);
			reuseDc.damage = num3 * (1f - PlayerStats.GetStat(EStat.DamageReductionMultiplier));
			reuseDc.damageBlockedByArmor = (int)(damage - num3);
			return reuseDc;
		}

		public static bool CheckEvade(Enemy enemy)
		{
			float stat = PlayerStats.GetStat(EStat.Evasion);
			return (double)Mathf.Max(0f, stat) >= MyRandom.random.NextDouble();
		}

		public static bool GetCritDamageMultiplier(float critChance, out float multiplier)
		{
			multiplier = 1f;
			int num = Mathf.FloorToInt(critChance);
			if ((double)(critChance - (float)num) > MyRandom.random.NextDouble())
			{
				num++;
			}
			if (num == 0)
			{
				return false;
			}
			if (num == 1)
			{
				multiplier = 2f;
			}
			else
			{
				multiplier = (float)(num + 1) + 0.5f * (float)num * (0.5f * (float)num);
			}
			return true;
		}

		public static void ApplyExecute(DamageContainer dc)
		{
			dc.damageEffect = EDamageEffect.Execute;
			dc.isExecute = true;
			if (!dc.enemy.IsBoss() && dc.enemy.enemyData.canBeExecuted)
			{
				dc.damage = dc.enemy.hp;
			}
			else
			{
				dc.damage = dc.enemy.maxHp * 0.02f;
			}
		}
	}
}
