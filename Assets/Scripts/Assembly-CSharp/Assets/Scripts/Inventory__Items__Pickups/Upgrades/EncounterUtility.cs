using System;
using System.Collections.Generic;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.InGame.Rewards.Effects;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Upgrades
{
	public class EncounterUtility
	{
		public static List<EStat> upgradableStatsShrines;

		public static List<EStat> upgradableStatsChaosAndGamble;

		private static List<EStat> upgradableStatsBalanceShrine;

		public static List<EStat> GetRandomStats(int amount)
		{
			List<EStat> list = new List<EStat>();
			List<EStat> list2 = new List<EStat>(upgradableStatsShrines);
			for (int i = 0; i < amount; i++)
			{
				int index = MyRandom.random.Next(0, list2.Count);
				list.Add(list2[index]);
				list2.RemoveAt(index);
			}
			return list;
		}

		public static List<EStat> GetRandomStatsChaosAndGamble(int amount)
		{
			List<EStat> list = new List<EStat>();
			List<EStat> list2 = new List<EStat>(upgradableStatsChaosAndGamble);
			for (int i = 0; i < amount; i++)
			{
				int index = MyRandom.random.Next(0, list2.Count);
				list.Add(list2[index]);
				list2.RemoveAt(index);
			}
			return list;
		}

		public static List<EStat> GetRandomStatsBalanceShrine(int amount)
		{
			List<EStat> list = new List<EStat>();
			List<EStat> list2 = new List<EStat>(upgradableStatsBalanceShrine);
			for (int i = 0; i < amount; i++)
			{
				int index = MyRandom.random.Next(0, list2.Count);
				list.Add(list2[index]);
				list2.RemoveAt(index);
			}
			return list;
		}

		public static List<EncounterOffer> GetRandomStatOffers(int amount, bool forceLegendary = false, bool useShrineStats = true)
		{
			List<EStat> obj = (useShrineStats ? GetRandomStats(amount) : GetRandomStatsChaosAndGamble(amount));
			List<EncounterOffer> list = new List<EncounterOffer>();
			foreach (EStat item in obj)
			{
				EncounterOffer encounterOffer = new EncounterOffer();
				ERarity rarity = Rarity.GetEncounterOfferRarity(PlayerStats.GetStat(EStat.Luck));
				if (forceLegendary)
				{
					rarity = ERarity.Legendary;
				}
				encounterOffer.rarity = rarity;
				StatModifier statModifier = new StatModifier();
				EStatModifyType type;
				float randomStatValue = GetRandomStatValue(item, out type);
				float multiplier = Rarity.GetMultiplier(encounterOffer.rarity);
				statModifier.modification = (float)Math.Round(randomStatValue * multiplier, 3);
				statModifier.stat = item;
				statModifier.modifyType = type;
				encounterOffer.effects = new EffectStat[1]
				{
					new EffectStat
					{
						effectType = EEncounterEffect.StatChange,
						statModifier = statModifier
					}
				};
				list.Add(encounterOffer);
			}
			return list;
		}

		public static List<EncounterOffer> GetBalanceShrineOffers(int amount)
		{
			List<EStat> randomStatsBalanceShrine = GetRandomStatsBalanceShrine(amount * 2);
			List<EncounterOffer> list = new List<EncounterOffer>();
			for (int i = 0; i < amount; i++)
			{
				EncounterOffer encounterOffer = new EncounterOffer();
				list.Add(encounterOffer);
				encounterOffer.effects = new EffectStat[2];
				encounterOffer.rarity = ERarity.Rare;
				StatModifier statModifier = new StatModifier
				{
					stat = randomStatsBalanceShrine[i * 2],
					modification = 2f,
					modifyType = EStatModifyType.Multiplication
				};
				encounterOffer.effects[0] = new EffectStat
				{
					effectType = EEncounterEffect.StatChangeBalanceShrine,
					statModifier = statModifier
				};
				encounterOffer.rarity = ERarity.Rare;
				StatModifier statModifier2 = new StatModifier
				{
					stat = randomStatsBalanceShrine[i * 2 + 1],
					modification = 0.5f,
					modifyType = EStatModifyType.Multiplication
				};
				encounterOffer.effects[1] = new EffectStat
				{
					effectType = EEncounterEffect.StatChangeBalanceShrine,
					statModifier = statModifier2
				};
			}
			return list;
		}

		private static float GetRandomStatValue(EStat stat, out EStatModifyType type)
		{
			type = EStatModifyType.Flat;
			switch (stat)
			{
			case EStat.MaxHealth:
				return 15f;
			case EStat.HealthRegen:
				return 20f;
			case EStat.Shield:
			case EStat.Thorns:
				return 5f;
			case EStat.Armor:
			case EStat.Evasion:
				return 0.05f;
			case EStat.SizeMultiplier:
			case EStat.DurationMultiplier:
			case EStat.MoveSpeedMultiplier:
				type = EStatModifyType.Addition;
				return 0.08f;
			case EStat.ProjectileSpeedMultiplier:
			case EStat.CritDamage:
			case EStat.EliteDamageMultiplier:
			case EStat.KnockbackMultiplier:
			case EStat.JumpHeight:
			case EStat.PowerupBoostMultiplier:
				type = EStatModifyType.Addition;
				return 0.1f;
			case EStat.DamageMultiplier:
				type = EStatModifyType.Addition;
				return 0.12f;
			case EStat.AttackSpeed:
				type = EStatModifyType.Addition;
				return 0.06f;
			case EStat.Projectiles:
			case EStat.ProjectileBounces:
			case EStat.ExtraJumps:
				type = EStatModifyType.Flat;
				return 1f;
			case EStat.Lifesteal:
				type = EStatModifyType.Flat;
				return 0.06f;
			case EStat.CritChance:
			case EStat.Luck:
				type = EStatModifyType.Flat;
				return 0.05f;
			case EStat.FallDamageReduction:
				type = EStatModifyType.Flat;
				return 0.1f;
			case EStat.PickupRange:
				type = EStatModifyType.Addition;
				return 0.2f;
			case EStat.GoldIncreaseMultiplier:
			case EStat.XpIncreaseMultiplier:
			case EStat.SilverIncreaseMultiplier:
				type = EStatModifyType.Addition;
				return 0.075f;
			case EStat.Difficulty:
				type = EStatModifyType.Flat;
				return 0.08f;
			case EStat.EliteSpawnIncrease:
				type = EStatModifyType.Addition;
				return 0.15f;
			case EStat.PowerupChance:
				type = EStatModifyType.Addition;
				return 0.05f;
			default:
				return 0f;
			}
		}

		static EncounterUtility()
		{
			upgradableStatsShrines = new List<EStat>
			{
				EStat.MaxHealth,
				EStat.HealthRegen,
				EStat.Shield,
				EStat.Thorns,
				EStat.Armor,
				EStat.Evasion,
				EStat.SizeMultiplier,
				EStat.DurationMultiplier,
				EStat.ProjectileSpeedMultiplier,
				EStat.DamageMultiplier,
				EStat.AttackSpeed,
				EStat.Projectiles,
				EStat.Lifesteal,
				EStat.CritChance,
				EStat.CritDamage,
				EStat.EliteDamageMultiplier,
				EStat.KnockbackMultiplier,
				EStat.MoveSpeedMultiplier,
				EStat.JumpHeight,
				EStat.PickupRange,
				EStat.Luck,
				EStat.GoldIncreaseMultiplier,
				EStat.XpIncreaseMultiplier,
				EStat.EliteSpawnIncrease,
				EStat.PowerupBoostMultiplier,
				EStat.PowerupChance,
				EStat.Difficulty,
				EStat.ExtraJumps
			};
			upgradableStatsChaosAndGamble = new List<EStat>
			{
				EStat.MaxHealth,
				EStat.HealthRegen,
				EStat.Shield,
				EStat.Thorns,
				EStat.Armor,
				EStat.Evasion,
				EStat.SizeMultiplier,
				EStat.DurationMultiplier,
				EStat.ProjectileSpeedMultiplier,
				EStat.DamageMultiplier,
				EStat.AttackSpeed,
				EStat.Projectiles,
				EStat.Lifesteal,
				EStat.CritChance,
				EStat.CritDamage,
				EStat.EliteDamageMultiplier,
				EStat.KnockbackMultiplier,
				EStat.MoveSpeedMultiplier,
				EStat.PickupRange,
				EStat.Luck,
				EStat.GoldIncreaseMultiplier,
				EStat.XpIncreaseMultiplier,
				EStat.EliteSpawnIncrease,
				EStat.PowerupBoostMultiplier,
				EStat.PowerupChance,
				EStat.Difficulty,
				EStat.ExtraJumps
			};
			upgradableStatsBalanceShrine = new List<EStat>
			{
				EStat.MaxHealth,
				EStat.HealthRegen,
				EStat.Shield,
				EStat.Thorns,
				EStat.Armor,
				EStat.Evasion,
				EStat.SizeMultiplier,
				EStat.DurationMultiplier,
				EStat.ProjectileSpeedMultiplier,
				EStat.DamageMultiplier,
				EStat.AttackSpeed,
				EStat.Lifesteal,
				EStat.CritChance,
				EStat.CritDamage,
				EStat.EliteDamageMultiplier,
				EStat.KnockbackMultiplier,
				EStat.MoveSpeedMultiplier,
				EStat.JumpHeight,
				EStat.FallDamageReduction,
				EStat.PickupRange,
				EStat.Luck,
				EStat.GoldIncreaseMultiplier,
				EStat.XpIncreaseMultiplier,
				EStat.PowerupBoostMultiplier,
				EStat.PowerupChance
			};
		}
	}
}
