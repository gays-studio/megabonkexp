using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Objects.Pooling;
using UnityEngine;
using UnityEngine.Localization;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemBorgor : ItemBase
	{
		public const int maxAmountAbsolute = 20;

		private const float maxSpawnDistance = 35f;

		private float baseChance = 0.02f;

		private float chancePerAmount = 0.01f;

		private float ratioHeal = 0.08f;

		private int flatHealPerAmount = 2;

		private int flatHeal = 10;

		private float chance;

		protected override void OnInitOrAmountChanged()
		{
			chance = baseChance + (float)(amount - 1) * chancePerAmount;
			flatHeal = 8 + flatHealPerAmount * amount;
		}

		private void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
		{
			if (!(MyRandom.random.NextDouble() > (double)chance) && !(enemy.enemyMovement.distanceToTarget >= 35f))
			{
				GameObject gameObject = PoolManager.Instance.borgorPool.Get();
				if (!(gameObject == null))
				{
					gameObject.transform.position = enemy.transform.position;
					gameObject.gameObject.SetActive(true);
					gameObject.GetComponent<Borgar>().Set(flatHeal, ratioHeal);
				}
			}
		}

		public override void Init()
		{
			Enemy.A_EnemyDied += OnEnemyDied;
		}

		public override void Cleanup()
		{
			Enemy.A_EnemyDied -= OnEnemyDied;
		}

		public static int GetMaxAmount()
		{
			return 20;
		}

		public ItemBorgor(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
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

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override bool HasOnHitEffectProc()
		{
			return false;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{
					"value1",
					$"+{baseChance * 100f}%"
				}
			};
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}
