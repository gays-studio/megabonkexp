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
	public class ItemGrandmasSecretTonic : ItemBase
	{
		private float critChanceTotal = 0.02f;

		private float baseRadius = 3f;

		private float radiusPerAmount = 1f;

		private float maxRadius = 8f;

		private float radius;

		private float damageSpreadMultiplier = 0.5f;

		private float procChance = 0.5f;

		private DamageContainer procDc = new DamageContainer(0f, "");

		private string damageSource = EItem.GrandmasSecretTonic.ToString();

		private Dictionary<Collider, float> numTimesEnemiesHit = new Dictionary<Collider, float>(EnemyManager.maxNumEnemiesPooled);

		private float totalDamage;

		private readonly List<Collider> _tmpKeys = new List<Collider>(EnemyManager.maxNumEnemiesPooled);

		private int maxProcsPerTick = 100;

		private int numProcsThisTick;

		protected override void OnInitOrAmountChanged()
		{
			float num = (baseRadius + (float)amount * radiusPerAmount) * PlayerStats.GetStat(EStat.SizeMultiplier);
			radius = Mathf.Clamp(num, 1f, maxRadius);
		}

		public ItemGrandmasSecretTonic(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
		}

		public override void Init()
		{
			SetStat(new StatModifier
			{
				stat = EStat.CritChance,
				modifyType = EStatModifyType.Flat,
				modification = critChanceTotal
			});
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
			if (numProcsThisTick >= maxProcsPerTick || !dc.crit || !ItemUtility.TryProc(procChance, dc.procCoefficient))
			{
				return;
			}
			numProcsThisTick++;
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, dc.enemy.GetCenterPosition(), radius, out var buffer);
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				if (!numTimesEnemiesHit.TryGetValue(buffer[i], out var value))
				{
					numTimesEnemiesHit[buffer[i]] = 0f;
				}
				numTimesEnemiesHit[buffer[i]] = value + dc.damage;
			}
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		public override void LateFixedUpdate()
		{
			totalDamage = 0f;
			_tmpKeys.Clear();
			foreach (Collider key in numTimesEnemiesHit.Keys)
			{
				_tmpKeys.Add(key);
			}
			foreach (Collider tmpKey in _tmpKeys)
			{
				if (EnemyManager.Instance.GetEnemy(tmpKey, out var enemy) && !(enemy == null) && !(enemy.gameObject == null))
				{
					float num = numTimesEnemiesHit[tmpKey];
					procDc.Reuse(0f, damageSource);
					procDc.damage = num * damageSpreadMultiplier;
					procDc.enemy = enemy;
					enemy.DamageFromPlayerOther(procDc);
					totalDamage += procDc.damage;
					GameObject gameObject = PoolManager.Instance.grandmaTonicPool.Get();
					if (gameObject != null)
					{
						gameObject.transform.position = enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.5f;
						gameObject.SetActive(value: true);
					}
				}
			}
			numTimesEnemiesHit.Clear();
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
					"value1",
					$"{procChance * 100f}%"
				},
				{
					"value2",
					$"{damageSpreadMultiplier * 100f}%"
				}
			};
		}
	}
}
