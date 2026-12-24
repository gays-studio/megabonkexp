using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemDragonfire : ItemBase
	{
		public float procChancePerAmount = 0.15f;

		private float procChance;

		private float burnChancePerAmount = 0.15f;

		private float burnChance;

		private string damageSource = EItem.Dragonfire.ToString();

		protected override void OnInitOrAmountChanged()
		{
			procChance = StatScaling.HyperbolicScaling((float)amount * procChancePerAmount);
			burnChance = StatScaling.HyperbolicScaling((float)amount * burnChancePerAmount);
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			if (dc.element == EElement.Fire)
			{
				TryProcBurn(dc);
			}
			if (!ItemUtility.TryProc(dc.procCoefficient, procChance))
			{
				return;
			}
			GameObject gameObject = PoolManager.Instance.firefieldPool.Get();
			if (!(gameObject == null))
			{
				gameObject.transform.position = RaycastUtility.RayToGround(dc.enemy.GetCenterPosition());
				float radius = Mathf.Clamp(PlayerStats.GetStat(EStat.SizeMultiplier) * 6f, 1f, 12f);
				float duration = Mathf.Clamp(PlayerStats.GetStat(EStat.DurationMultiplier) * 2f, 1f, 3f);
				gameObject.GetComponent<Firefield>().Set(dc.enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.5f, dc.enemy.GetFeetPosition(), radius, duration, dc.damage, null, damageSource);
			}
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		private void TryProcBurn(DamageContainer dc, float overrideProcCoefficient = -1f)
		{
			float procCoefficient = ((overrideProcCoefficient == -1f) ? dc.procCoefficient : overrideProcCoefficient);
			if (ItemUtility.TryProc(procCoefficient, burnChance))
			{
				dc.enemy.AddDebuff(EDebuff.Burn, dc, 3f);
			}
		}

		public ItemDragonfire(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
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

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			return new Dictionary<string, object>
			{
				{
					"value1",
					$"{procChancePerAmount * 100f}%"
				}
			};
		}
	}
}
