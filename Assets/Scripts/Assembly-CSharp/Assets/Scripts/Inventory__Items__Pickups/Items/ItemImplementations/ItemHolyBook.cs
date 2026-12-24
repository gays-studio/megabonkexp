using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemHolyBook : ItemBase
	{
		public static Action<float> A_OnUse;

		private float maxHpPerAmount = 100f;

		private float hpRegenPerAmount = 50f;

		private float overhealPerAmount = 0.25f;

		private float radius;

		private float radiusPerAmount = 1f;

		private float healsThisTick;

		private float nextDamageTime;

		private float cooldown = 1.5f;

		private string damageSource = EItem.HolyBook.ToString();

		private DamageContainer dc = new DamageContainer(0.5f, EItem.HolyBook.ToString());

		protected override void OnInitOrAmountChanged()
		{
			SetStat(new StatModifier
			{
				stat = EStat.MaxHealth,
				modifyType = EStatModifyType.Flat,
				modification = (float)amount * maxHpPerAmount
			});
			SetStat(new StatModifier
			{
				stat = EStat.HealthRegen,
				modifyType = EStatModifyType.Flat,
				modification = (float)amount * hpRegenPerAmount
			});
			SetStat(new StatModifier
			{
				stat = EStat.Overheal,
				modifyType = EStatModifyType.Flat,
				modification = (float)amount * overhealPerAmount
			});
			radius = 5f + (float)amount * radiusPerAmount;
		}

		public ItemHolyBook(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
		}

		public override void Init()
		{
			PlayerHealth.A_Heal += OnHeal;
		}

		public override void Cleanup()
		{
			PlayerHealth.A_Heal -= OnHeal;
		}

		private void OnHeal(PlayerHealth ph, float hpHealed, bool isShield)
		{
			if (!isShield)
			{
				healsThisTick += hpHealed;
			}
		}

		public override void Tick()
		{
			if (healsThisTick <= 0f || MyTime.time < nextDamageTime)
			{
				return;
			}
			nextDamageTime = MyTime.time + cooldown;
			float baseDamage = MyPlayer.Instance.GetBaseDamage() * 0.5f * healsThisTick;
			float num = radius * PlayerStats.GetStat(EStat.SizeMultiplier);
			healsThisTick = 0f;
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, MyPlayer.Instance.transform.position, num, out var buffer);
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy))
				{
					dc = WeaponUtility.GetDamageContainer(dc, baseDamage, 0.5f, damageSource, Vector3.zero, enemy);
					enemy.DamageFromPlayerOther(dc);
					if (i < 10)
					{
						Vector3 hitPos = enemy.collider.ClosestPoint(MyPlayer.Instance.transform.position);
						EffectManager.Instance.EnemyHitEffect(hitPos, Vector3.zero, hitEnemy: true, damageSource, null, useSfx: true);
					}
				}
			}
			A_OnUse?.Invoke(num);
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
		}

		public override bool HasPreAttackProc()
		{
			return false;
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override bool HasOnHitEffectProc()
		{
			return false;
		}

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			return new Dictionary<string, object>
			{
				{
					"stat1",
					EnumUtility.EnumToReadable(EStat.MaxHealth) ?? ""
				},
				{
					"stat2",
					EnumUtility.EnumToReadable(EStat.HealthRegen) ?? ""
				},
				{
					"value1",
					$"{maxHpPerAmount}"
				},
				{
					"value2",
					$"{hpRegenPerAmount}"
				}
			};
		}
	}
}
