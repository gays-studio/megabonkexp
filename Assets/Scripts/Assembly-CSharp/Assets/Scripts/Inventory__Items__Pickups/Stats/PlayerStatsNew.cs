using System;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts._Data.ShopItems;
using Assets.Scripts._Data.Tomes;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
	public class PlayerStatsNew
	{
		public Dictionary<EStat, float> stats;

		public Dictionary<EStat, float> rawStats = new Dictionary<EStat, float>();

		public Dictionary<EStat, StatComponents> statValuesMap = new Dictionary<EStat, StatComponents>();

		private PlayerInventory playerInventory;

		public static Action<EStat> A_StatUpdate;

		private HashSet<EStat> queuedUpdateStats = new HashSet<EStat>();

		private Dictionary<EStat, HashSet<EShopItem>> statToShopItems;

		private bool ignoreShopItems;

		private readonly List<EStat> statsToUpdateBuffer = new List<EStat>();

		public PlayerStatsNew(PlayerInventory inventory, bool ignoreShopItems = false)
		{
			this.ignoreShopItems = ignoreShopItems;
			playerInventory = inventory;
			stats = new Dictionary<EStat, float>();
			rawStats = new Dictionary<EStat, float>();
			statValuesMap = new Dictionary<EStat, StatComponents>();
			statToShopItems = new Dictionary<EStat, HashSet<EShopItem>>();
			foreach (EStat value in Enum.GetValues(typeof(EStat)))
			{
				float baseValue = GetBaseValue(value);
				stats.Add(value, baseValue);
				rawStats.Add(value, baseValue);
				statToShopItems[value] = new HashSet<EShopItem>();
				statValuesMap[value] = new StatComponents();
			}
			foreach (EStat value2 in Enum.GetValues(typeof(EStat)))
			{
				UpdateStat(value2);
			}
			PlayerStatusEffects.A_StatusModifiedStat += QueueUpdateStat;
			TomeInventory.A_TomeUpgrade += QueueUpdateStatTome;
			StatInventory.A_StatsChanged += QueueUpdateStat;
			ItemInventory.A_StatsChanged += QueueUpdateStat;
			PassiveAbility.A_StatModified += QueueUpdateStat;
		}

		public void OnDestroy()
		{
			PlayerStatusEffects.A_StatusModifiedStat -= QueueUpdateStat;
			TomeInventory.A_TomeUpgrade -= QueueUpdateStatTome;
			StatInventory.A_StatsChanged -= QueueUpdateStat;
			ItemInventory.A_StatsChanged -= QueueUpdateStat;
			PassiveAbility.A_StatModified -= QueueUpdateStat;
		}

		public void Tick()
		{
			TryPopStatUpdatesQueue();
		}

		private void TryPopStatUpdatesQueue()
		{
			if (queuedUpdateStats.Count <= 0)
			{
				return;
			}
			statsToUpdateBuffer.Clear();
			statsToUpdateBuffer.AddRange(queuedUpdateStats);
			queuedUpdateStats.Clear();
			foreach (EStat item in statsToUpdateBuffer)
			{
				UpdateStat(item);
			}
		}

		public void ForceUpdateStats()
		{
			TryPopStatUpdatesQueue();
		}

		private void QueueUpdateStatTome(ETome eTome, EStat stat)
		{
			queuedUpdateStats.Add(stat);
		}

		private void QueueUpdateStat(EStat stat)
		{
			queuedUpdateStats.Add(stat);
		}

		private void UpdateStat(EStat stat)
		{
			float baseValue = GetBaseValue(stat);
			float flatValues = 0f;
			float additionValues = 0f;
			float multiplicationValues = 1f;
			foreach (StatModifier statModifier in playerInventory.characterData.statModifiers)
			{
				if (statModifier.stat == stat)
				{
					ApplyStatModifier(statModifier, 1, ref flatValues, ref additionValues, ref multiplicationValues);
				}
			}
			if (playerInventory.tomeInventory.statToTomes.ContainsKey(stat))
			{
				foreach (ETome item in playerInventory.tomeInventory.statToTomes[stat])
				{
					StatModifier modifier = playerInventory.tomeInventory.tomeUpgrade[item];
					ApplyStatModifier(modifier, 1, ref flatValues, ref additionValues, ref multiplicationValues);
				}
			}
			foreach (ItemBase value in playerInventory.itemInventory.items.Values)
			{
				if (!value.statModifiers.ContainsKey(stat))
				{
					continue;
				}
				foreach (StatModifier modifier2 in value.statModifiers[stat].GetModifiers())
				{
					ApplyStatModifier(modifier2, 1, ref flatValues, ref additionValues, ref multiplicationValues);
				}
			}
			foreach (StatusEffect value2 in playerInventory.statusEffects.statusEffects.Values)
			{
				StatModifier[] modifiers = value2.modifiers;
				foreach (StatModifier statModifier2 in modifiers)
				{
					if (statModifier2.stat == stat)
					{
						ApplyStatModifier(statModifier2, 1, ref flatValues, ref additionValues, ref multiplicationValues);
					}
				}
			}
			if (playerInventory.statInventory.permanentChanges.ContainsKey(stat))
			{
				foreach (StatModifier item2 in playerInventory.statInventory.permanentChanges[stat])
				{
					ApplyStatModifier(item2, 1, ref flatValues, ref additionValues, ref multiplicationValues);
				}
			}
			if (playerInventory.statInventory.temporaryChanges.ContainsKey(stat))
			{
				foreach (TemporaryStat item3 in playerInventory.statInventory.temporaryChanges[stat])
				{
					ApplyStatModifier(item3.modifier, 1, ref flatValues, ref additionValues, ref multiplicationValues);
				}
			}
			foreach (StatModifier value3 in playerInventory.statInventory.movingStats.Values)
			{
				if (value3.stat == stat)
				{
					ApplyStatModifier(value3, 1, ref flatValues, ref additionValues, ref multiplicationValues);
				}
			}
			if (playerInventory.passiveAbility != null && playerInventory.passiveAbility.statModifiers.ContainsKey(stat))
			{
				foreach (StatModifier modifier3 in playerInventory.passiveAbility.statModifiers[stat].GetModifiers())
				{
					ApplyStatModifier(modifier3, 1, ref flatValues, ref additionValues, ref multiplicationValues);
				}
			}
			float num = baseValue + flatValues;
			float num2 = 1f + additionValues;
			float num3 = num * num2 * multiplicationValues;
			rawStats[stat] = num3;
			float value4 = CheckFinalValue(stat, num3);
			stats[stat] = value4;
			statValuesMap[stat].SetValues(num, num2, multiplicationValues);
			A_StatUpdate?.Invoke(stat);
		}

		private void ApplyStatModifier(StatModifier modifier, int amount, ref float flatValues, ref float additionValues, ref float multiplicationValues)
		{
			switch (modifier.modifyType)
			{
				case EStatModifyType.Addition:
					additionValues += modifier.GetModificationTotal(amount);
					break;
				case EStatModifyType.Multiplication:
					multiplicationValues *= modifier.GetModificationTotal(amount);
					break;
				case EStatModifyType.Flat:
					flatValues += modifier.GetModificationTotal(amount);
					break;
			}
		}

		private float CheckFinalValue(EStat stat, float value)
		{
			switch (stat)
			{
				case EStat.MaxHealth:
					return Mathf.Clamp(value, 1f, int.MaxValue);
				case EStat.Armor:
					return StatScaling.HyperbolicScaling(value, 0.999f, 0.75f);
				case EStat.Evasion:
					return StatScaling.HyperbolicScaling(value, 0.999f, 1f);
				default:
					return value;
			}
		}

		public static float GetBaseValue(EStat stat)
		{
			switch (stat)
			{
				case EStat.MaxHealth:
					return 100f;
				case EStat.HealthRegen:
					return 10f;
				case EStat.JumpHeight:
					return 7f;
				case EStat.PickupRange:
					return 5f;
				case EStat.Evasion:
				case EStat.CritChance:
					return 0.01f;
				case EStat.DamageCooldownMultiplier:
				case EStat.SizeMultiplier:
				case EStat.DurationMultiplier:
				case EStat.ProjectileSpeedMultiplier:
				case EStat.DamageMultiplier:
				case EStat.AttackSpeed:
				case EStat.CritDamage:
				case EStat.FireDamage:
				case EStat.IceDamage:
				case EStat.LightningDamage:
				case EStat.EliteDamageMultiplier:
				case EStat.KnockbackMultiplier:
				case EStat.MoveSpeedMultiplier:
				case EStat.GoldIncreaseMultiplier:
				case EStat.XpIncreaseMultiplier:
				case EStat.ChestIncreaseMultiplier:
				case EStat.ChestPriceMultiplier:
				case EStat.EliteSpawnIncrease:
				case EStat.PowerupBoostMultiplier:
				case EStat.PowerupChance:
				case EStat.HealingMultiplier:
				case EStat.SilverIncreaseMultiplier:
				case EStat.EnemyAmountMultiplier:
				case EStat.EnemySizeMultiplier:
				case EStat.EnemySpeedMultiplier:
				case EStat.EnemyHpMultiplier:
				case EStat.EnemyDamageMultiplier:
				case EStat.EnemyScalingMultiplier:
				case EStat.PoisonDamageMultiplier:
					return 1f;
				default:
					return 0f;
			}
		}

		public float GetStat(EStat stat)
		{
			float num = stats[stat];
			if (stat == EStat.MaxHealth)
			{
				return Mathf.Max(num, 1f);
			}
			if (stat == EStat.ProjectileBounces || stat == EStat.Projectiles)
			{
				return Mathf.FloorToInt(num);
			}
			return num;
		}

		public float GetRawStat(EStat stat)
		{
			return rawStats[stat];
		}

		public float GetUnclampedStat(EStat stat)
		{
			return stats[stat];
		}
	}
}
