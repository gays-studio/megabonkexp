using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Objects.Pooling;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemSoulHarvester : ItemBase
	{
		private string damageSource;

		public const int maxProjectiles = 100;

		private int numProjectiles;

		private float damageMultiplier;

		private float range;

		private Dictionary<GameObject, ItemProjectile> projectileLookup;

		public override void Init()
		{
			Enemy.A_EnemyReleasedFromPool += OnEnemyDied;
		}

		public override void Cleanup()
		{
			Enemy.A_EnemyReleasedFromPool -= OnEnemyDied;
		}

		protected override void OnInitOrAmountChanged()
		{
			damageMultiplier = amount;
		}

		private float GetDamage()
		{
			return MyPlayer.Instance.GetBaseDamage() * damageMultiplier * 1.75f - 9f;
		}

		private void OnEnemyDied(Enemy enemy)
		{
			for (int i = 0; i < numProjectiles; i++)
			{
				SpawnProjectile(enemy.transform.position);
			}
		}

		private void SpawnProjectile(Vector3 pos)
		{
			GameObject gameObject = PoolManager.Instance.angrySoulPool.Get();
			if (!((UnityEngine.Object)gameObject == (UnityEngine.Object)null))
			{
				gameObject.SetActive(true);
				if (!projectileLookup.ContainsKey(gameObject))
				{
					projectileLookup.Add(gameObject, gameObject.GetComponent<ItemProjectile>());
				}
				projectileLookup[gameObject].Set(pos, GetDamage(), 0.85f, damageSource, PoolManager.Instance.angrySoulPool, 0, 1, 3.5f, range);
			}
		}

		public override void Tick()
		{
		}

		public ItemSoulHarvester(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			damageSource = EItem.SoulHarvester.ToString();
			numProjectiles = 2;
			range = 50f;
			projectileLookup = new Dictionary<GameObject, ItemProjectile>(100);
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override bool HasOnHitEffectProc()
		{
			return false;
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
			dictionary.Add("value1", $"{numProjectiles}");
			return dictionary;
		}
	}
}
