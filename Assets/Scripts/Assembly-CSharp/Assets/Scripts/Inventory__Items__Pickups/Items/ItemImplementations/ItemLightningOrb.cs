using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemLightningOrb : ItemBase
	{
		public float procChancePerAmount = 0.25f;

		private float procChance;

		private float stunChancePerAmount = 0.25f;

		private float stunChance;

		private float baseRadius = 40f;

		public float damageRatio = 0.4f;

		public float damageRatioPerAmount = 0.4f;

		private float foundEnemiesAtTime;

		private string damageSource = EItem.LightningOrb.ToString();

		private DamageContainer yepDc = new DamageContainer(0f, "");

		private List<int> availableIndexes = new List<int>(EnemyManager.maxNumEnemiesPooled);

		private int numEnemies;

		private Collider[] enemies = new Collider[0];

		public ItemLightningOrb(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
		}

		protected override void OnInitOrAmountChanged()
		{
			procChance = StatScaling.HyperbolicScaling((float)amount * procChancePerAmount, 0.9f, 0.6f);
			stunChance = StatScaling.HyperbolicScaling((float)amount * stunChancePerAmount, 0.9f, 0.6f);
			damageRatio = (float)amount * damageRatioPerAmount;
		}

		public override void Tick()
		{
			availableIndexes.Clear();
			numEnemies = -1;
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			if (dc.element == EElement.Lightning)
			{
				TryProcStun(dc);
			}
			if (!ItemUtility.TryProc(dc.procCoefficient, procChance))
			{
				return;
			}
			if (numEnemies == -1)
			{
				numEnemies = EnemyTargeting.GetEnemiesInRadiusSafe(this, MyPlayer.Instance.transform.position, baseRadius, out enemies);
				availableIndexes.Clear();
				for (int i = 0; i < numEnemies; i++)
				{
					availableIndexes.Add(i);
				}
			}
			if (numEnemies == 0 || availableIndexes.Count <= 0)
			{
				return;
			}
			int index = UnityEngine.Random.Range(0, availableIndexes.Count);
			int num = availableIndexes[index];
			if (!EnemyManager.Instance.GetEnemy(enemies[num], out var enemy))
			{
				return;
			}
			float bounceRange = 8f * PlayerStats.GetStat(EStat.SizeMultiplier);
			yepDc.Reuse(0f, damageSource);
			yepDc.damage = dc.damage * damageRatio;
			yepDc.element = EElement.Lightning;
			yepDc.enemy = enemy;
			WeaponUtility.LightningStrike(enemy, 0, yepDc, bounceRange, 0f);
			TryProcStun(yepDc, 1f);
			if (enemy.IsDeadOrDyingNextFrame() && availableIndexes.Count > 0 && num < availableIndexes.Count)
			{
				int index2 = availableIndexes.Count - 1;
				if (num != index2)
				{
					availableIndexes[num] = availableIndexes[index2];
				}
				availableIndexes.RemoveAt(index2);
			}
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		private void TryProcStun(DamageContainer dc, float overrideProcCoefficient = -1f)
		{
			float procCoefficient = ((overrideProcCoefficient == -1f) ? dc.procCoefficient : overrideProcCoefficient);
			if (ItemUtility.TryProc(procCoefficient, stunChance))
			{
				dc.enemy.AddDebuff(EDebuff.Stun, dc, 3f);
			}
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
			return new Dictionary<string, object> { 
			{
				"value1",
				$"{procChancePerAmount * 100f}%"
			} };
		}
	}
}
