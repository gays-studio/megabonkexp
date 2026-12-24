using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemGlovesBlood : ItemBase
	{
		public float readyAtTime;

		private float cooldown = 9f;

		private float baseDamageMultiplier = 3.15f;

		private float baseRadius = 10f;

		private float healPercentage = 0.075f;

		private static string damageSource;

		private DamageContainer reuseDc = new DamageContainer(0f, damageSource);

		private EffectPlayer fx;

		public ItemGlovesBlood(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			if (MyTime.time < readyAtTime)
			{
				return;
			}
			readyAtTime = MyTime.time + 0.02f;
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, dc.enemy.transform.position, baseRadius, out var buffer);
			if (enemiesInRadiusSafe <= 0)
			{
				return;
			}
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy))
				{
					reuseDc = WeaponUtility.GetDamageContainer(reuseDc, GetDamage(), 0f, damageSource, Vector3.zero, enemy);
					enemy.DamageFromPlayerOther(reuseDc);
					enemy.AddDebuff(EDebuff.Bloodmark, reuseDc, 5f, amount);
					int num = Mathf.RoundToInt((float)MyPlayer.Instance.inventory.playerHealth.maxHp * healPercentage);
					MyPlayer.Instance.inventory.playerHealth.Heal(num);
				}
			}
			readyAtTime = MyTime.time + cooldown;
			if (fx == null)
			{
				fx = UnityEngine.Object.Instantiate(EffectManager.Instance.gloveBlood).GetComponent<EffectPlayer>();
			}
			fx.gameObject.SetActive(value: true);
			fx.transform.position = dc.enemy.transform.position;
			fx.Play();
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		private float GetDamage()
		{
			return baseDamageMultiplier * (float)amount * MyPlayer.Instance.GetBaseDamage();
		}

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			return new Dictionary<string, object>
			{
				{
					"value",
					$"{healPercentage * 100f}%"
				},
				{
					"time_seconds",
					$"{cooldown}s"
				}
			};
		}

		protected override void OnInitOrAmountChanged()
		{
		}

		public override void Init()
		{
		}

		public override void Cleanup()
		{
		}

		public override void Tick()
		{
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
		}

		public override bool HasPreAttackProc()
		{
			return false;
		}

		static ItemGlovesBlood()
		{
			damageSource = EItem.GloveBlood.ToString();
		}
	}
}
