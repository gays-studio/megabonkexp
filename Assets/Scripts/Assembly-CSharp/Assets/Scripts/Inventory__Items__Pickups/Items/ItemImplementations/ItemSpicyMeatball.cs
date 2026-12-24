using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemSpicyMeatball : ItemBase
	{
		private float baseRadius;

		private float radiusPerAmount;

		private float maxRadius;

		private float radius;

		private float damageSpreadMultiplier;

		private float procChance;

		private string damageSource;

		private DamageContainer reuseDc;

		private int maxProcsPerTick;

		private int numProcsThisTick;

		protected override void OnInitOrAmountChanged()
		{
			float num = (float)amount * radiusPerAmount + baseRadius;
			radius = Mathf.Clamp(num * PlayerStats.GetStat(EStat.SizeMultiplier), 1f, maxRadius);
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			if (numProcsThisTick >= maxProcsPerTick || !ItemUtility.TryProc(procChance, dc.procCoefficient))
			{
				return;
			}
			numProcsThisTick++;
			Collider[] buffer;
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, dc.enemy.GetCenterPosition(), radius, out buffer);
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy))
				{
					reuseDc.Reuse(0f, damageSource);
					reuseDc.damage = dc.damage * damageSpreadMultiplier;
					reuseDc.enemy = enemy;
					enemy.DamageFromPlayerOther(reuseDc);
				}
			}
			GameObject gameObject = PoolManager.Instance.spicyMeatballPool.Get();
			if ((UnityEngine.Object)gameObject != (UnityEngine.Object)null)
			{
				gameObject.transform.position = dc.enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.4f;
				gameObject.SetActive(true);
			}
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		public override void Tick()
		{
			numProcsThisTick = 0;
		}

		public ItemSpicyMeatball(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			baseRadius = 3f;
			radiusPerAmount = 1f;
			maxRadius = 8f;
			damageSpreadMultiplier = 0.65f;
			procChance = 0.25f;
			damageSource = EItem.SpicyMeatball.ToString();
			reuseDc = new DamageContainer(0f, EItem.SpicyMeatball.ToString());
			maxProcsPerTick = 50;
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

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.DamageMultiplier) ?? "");
			dictionary.Add("value1", $"{procChance * 100f}%");
			dictionary.Add("value2", $"{damageSpreadMultiplier * 100f}%");
			return dictionary;
		}
	}
}
