using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemGlovesCursed : ItemBase
	{
		public float procChancePerAmount = 0.05f;

		private float procChance;

		private float difficultyPerAmount = 0.1f;

		private float maxHpMultiplierPerAmount = 0.8f;

		private float baseDamageMultiplier = 0.85f;

		private float baseRadius = 4f;

		private static string damageSource;

		private DamageContainer reuseDc = new DamageContainer(0f, damageSource);

		private EffectPlayer fx;

		private int maxProcsPerTick = 250;

		private int numProcsThisTick;

		public ItemGlovesCursed(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
		}

		protected override void OnInitOrAmountChanged()
		{
			procChance = StatScaling.HyperbolicScaling((float)amount * procChancePerAmount, 0.5f, 0.8f);
			SetStat(new StatModifier
			{
				modification = Mathf.Pow(maxHpMultiplierPerAmount, amount),
				stat = EStat.MaxHealth,
				modifyType = EStatModifyType.Multiplication
			});
			SetStat(new StatModifier
			{
				modification = (float)amount * difficultyPerAmount,
				stat = EStat.Difficulty,
				modifyType = EStatModifyType.Flat
			});
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			if (numProcsThisTick >= maxProcsPerTick || !ItemUtility.TryProc(dc.procCoefficient, procChance))
			{
				return;
			}
			numProcsThisTick++;
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, dc.enemy.transform.position, baseRadius, out var buffer);
			if (enemiesInRadiusSafe <= 0)
			{
				return;
			}
			reuseDc = WeaponUtility.GetDamageContainer(reuseDc, GetDamage(), 0f, damageSource, Vector3.zero, dc.enemy);
			float damage = reuseDc.damage;
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy))
				{
					reuseDc.damage = damage;
					reuseDc.enemy = enemy;
					enemy.DamageFromPlayerOther(reuseDc);
				}
			}
			if (fx == null)
			{
				fx = UnityEngine.Object.Instantiate(EffectManager.Instance.gloveCurse).GetComponent<EffectPlayer>();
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

		public override void Tick()
		{
			numProcsThisTick = 0;
		}

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			return new Dictionary<string, object>
			{
				{
					"chance",
					$"{procChancePerAmount * 100f}%"
				},
				{
					"stat1",
					EnumUtility.EnumToReadable(EStat.Difficulty) ?? ""
				},
				{
					"value1",
					$"+{difficultyPerAmount * 100f}%"
				},
				{
					"stat2",
					EnumUtility.EnumToReadable(EStat.MaxHealth) ?? ""
				},
				{
					"value2",
					$"{maxHpMultiplierPerAmount}x"
				}
			};
		}

		public override void Init()
		{
		}

		public override void Cleanup()
		{
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
		}

		public override bool HasPreAttackProc()
		{
			return false;
		}

		static ItemGlovesCursed()
		{
			damageSource = EItem.GloveCurse.ToString();
		}
	}
}
