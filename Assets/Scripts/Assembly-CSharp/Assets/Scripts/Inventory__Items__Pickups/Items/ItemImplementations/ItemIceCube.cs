using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Objects.Pooling;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemIceCube : ItemBase
	{
		public float procChancePerAmount = 0.2f;

		private float procChance;

		private float freezeChancePerAmount = 0.4f;

		private float freezeChance;

		public float damageRatio = 0.8f;

		public float damageRatioPerAmount = 0.4f;

		private string damageSource = EItem.IceCube.ToString();

		private DamageContainer reuseDc = new DamageContainer(0f, EItem.IceCube.ToString());

		public static Action A_FreezeEnemy;

		public ItemIceCube(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
		}

		protected override void OnInitOrAmountChanged()
		{
			procChance = StatScaling.HyperbolicScaling((float)amount * procChancePerAmount);
			freezeChance = StatScaling.HyperbolicScaling((float)amount * freezeChancePerAmount, 1f, 0.6f);
			damageRatio = (float)amount * damageRatioPerAmount;
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			if (dc.element == EElement.Ice)
			{
				TryProcFreeze(dc);
			}
			if (ItemUtility.TryProc(dc.procCoefficient, procChance))
			{
				GameObject gameObject = PoolManager.Instance.freezeFxPool.Get();
				if (gameObject != null)
				{
					gameObject.transform.position = dc.enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.5f;
				}
				reuseDc.damage = dc.damage * damageRatio;
				reuseDc.enemy = dc.enemy;
				reuseDc.element = EElement.Ice;
				dc.enemy.DamageFromPlayerOther(reuseDc);
				TryProcFreeze(reuseDc, 1f);
			}
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		private void TryProcFreeze(DamageContainer dc, float overrideProcCoefficient = -1f)
		{
			float procCoefficient = ((overrideProcCoefficient == -1f) ? dc.procCoefficient : overrideProcCoefficient);
			if (ItemUtility.TryProc(procCoefficient, freezeChance))
			{
				dc.enemy.AddDebuff(EDebuff.Freeze, dc, 3f);
				A_FreezeEnemy?.Invoke();
			}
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
			return new Dictionary<string, object> { 
			{
				"value1",
				$"{procChancePerAmount * 100f}%"
			} };
		}
	}
}
