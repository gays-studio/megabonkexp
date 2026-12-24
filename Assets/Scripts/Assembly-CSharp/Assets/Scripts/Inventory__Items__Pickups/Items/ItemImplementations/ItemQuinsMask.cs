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
	public class ItemQuinsMask : ItemBase
	{
		private float thornsPerAmount;

		private float baseRadius;

		private float radiusPerAmount;

		private float maxRadius;

		private float radius;

		private float damageSpreadMultiplier;

		private float procChance;

		private HashSet<string> damageSources;

		private DamageContainer procDc;

		public static string damageSource;

		private string aegisDamageSource;

		private int maxProcsPerTick;

		private int numProcsThisTick;

		protected override void OnInitOrAmountChanged()
		{
			float num = (float)amount * radiusPerAmount + baseRadius;
			radius = Mathf.Clamp(num * PlayerStats.GetStat(EStat.SizeMultiplier), 1f, maxRadius);
			StatModifier statModifier = new StatModifier
			{
				stat = EStat.Thorns,
				modifyType = EStatModifyType.Flat,
				modification = (float)amount * thornsPerAmount
			};
			SetStat(statModifier);
		}

		public ItemQuinsMask(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			thornsPerAmount = 20f;
			baseRadius = 5f;
			radiusPerAmount = 1f;
			maxRadius = 10f;
			damageSpreadMultiplier = 0.5f;
			procChance = 0.5f;
			procDc = new DamageContainer(0f, "");
			maxProcsPerTick = 100;
		}

		public override void Init()
		{
			if ((UnityEngine.Object)DataManager.Instance != (UnityEngine.Object)null)
			{
				aegisDamageSource = DataManager.Instance.GetWeapon(EWeapon.Aegis).damageSourceName;
			}
			damageSources = new HashSet<string>
			{
				PlayerHealth.thornsDamageSource,
				ItemCactus.damageSource,
				aegisDamageSource,
				ItemElectricPlug.damageSource
			};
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

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			if (numProcsThisTick >= maxProcsPerTick || !damageSources.Contains(dc.damageSource) || !ItemUtility.TryProc(procChance, dc.procCoefficient))
			{
				return;
			}
			numProcsThisTick++;
			Collider[] buffer;
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, dc.enemy.GetCenterPosition(), radius, out buffer);
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy) && !((UnityEngine.Object)enemy == (UnityEngine.Object)null) && !enemy.IsDead())
				{
					procDc.Reuse(0f, damageSource);
					procDc.damage = dc.damage * damageSpreadMultiplier;
					procDc.enemy = enemy;
					enemy.DamageFromPlayerOther(procDc);
				}
			}
			GameObject gameObject = PoolManager.Instance.quinMaskPool.Get();
			if ((UnityEngine.Object)gameObject != (UnityEngine.Object)null)
			{
				gameObject.transform.position = dc.enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.5f;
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

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("value1", $"{procChance * 100f}%");
			return dictionary;
		}

		static ItemQuinsMask()
		{
			damageSource = EItem.QuinsMask.ToString();
		}
	}
}
