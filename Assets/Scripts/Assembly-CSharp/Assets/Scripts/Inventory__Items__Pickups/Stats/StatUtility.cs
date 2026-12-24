using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
	public static class StatUtility
	{
		public static string GetUpgradeDescriptionWeapon(List<StatModifier> modifiers, WeaponData weaponData)
		{
			string text = "";
			for (int i = 0; i < modifiers.Count; i++)
			{
				text += GetUpgradeDescriptionWeaponModifier(modifiers[i], weaponData);
				if (i < modifiers.Count - 1)
				{
					text += "\n";
				}
			}
			return text;
		}

		public static string GetUpgradeDescriptionTome(List<StatModifier> modifiers, TomeData tomeData)
		{
			string text = "";
			for (int i = 0; i < modifiers.Count; i++)
			{
				text += GetUpgradeDescriptionTomeModifier(modifiers[i], tomeData);
				if (i < modifiers.Count - 1)
				{
					text += "\n";
				}
			}
			return text;
		}

		public static string GetUpgradeDescriptionWeaponModifier(StatModifier modifier, WeaponData weaponData, string color = "#ffffff")
		{
			string tooltipString = Tooltip.GetTooltipString(modifier.stat, "#ffe88a");
			WeaponBase weaponBase = MyPlayer.Instance.inventory.weaponInventory.weapons[weaponData.eWeapon];
			float value = weaponBase.GetValue(modifier.stat);
			float testUpdateStat = weaponBase.GetTestUpdateStat(modifier.stat, modifier);
			return tooltipString + ": " + GetWeaponModificationString(modifier.modifyType, modifier.stat, value, addOneToMultiplication: false) + " <sprite name=arrow> <color=green>" + GetWeaponModificationString(modifier.modifyType, modifier.stat, testUpdateStat, addOneToMultiplication: false) + "</color>";
		}

		public static string GetUpgradeDescriptionTomeModifier(StatModifier modifier, TomeData tomeData, string color = "#ffffff")
		{
			string tooltipString = Tooltip.GetTooltipString(modifier.stat, "#ffe88a");
			float num = 0f;
			float value = modifier.modification;
			bool addOneToMultiplication = true;
			if (tomeData != null && MyPlayer.Instance.inventory.tomeInventory.HasTome(tomeData.eTome))
			{
				num = MyPlayer.Instance.inventory.tomeInventory.tomeUpgrade[tomeData.eTome].modification;
				value = num + modifier.modification;
				addOneToMultiplication = false;
			}
			return tooltipString + ": " + GetModificationString(modifier.modifyType, modifier.stat, num, addOneToMultiplication, usePrefix: false) + " <sprite name=arrow> <color=green>" + GetModificationString(modifier.modifyType, modifier.stat, value, addOneToMultiplication, usePrefix: false) + "</color>";
		}

		public static string GetUpgradeDescriptionStat(StatModifier modifier, string color = "#ffffff")
		{
			string tooltipString = Tooltip.GetTooltipString(modifier.stat, "#ffe88a");
			string text = EncapsulateNumber(GetModificationString(modifier.modifyType, modifier.stat, modifier.modification, addOneToMultiplication: true, usePrefix: true), color);
			Dictionary<string, string> smartStrings = new Dictionary<string, string>
			{
				{
					"upgrade",
					text + " " + tooltipString
				}
			};
			return LocalizationUtility.GetLocalizedString("Game_Ui", "SHRINE_CHARGE_UPGRADE", smartStrings);
		}

		public static string EncapsulateNumber(string number, string color)
		{
			return "<b><color=" + color + ">" + number + "</color></b>";
		}

		public static string EncapsulateNumber(float number, string color)
		{
			return string.Format("<b><color={0}>{1}</color></b>", color, number);
		}

		public static string GetModificationString(StatModifier modifier, bool addOneToMultiplication = true)
		{
			return GetModificationString(modifier.modifyType, modifier.stat, modifier.modification, addOneToMultiplication, usePrefix: true);
		}

		public static string GetModificationString(EStatModifyType modifyType, EStat stat, float value, bool addOneToMultiplication = true, bool usePrefix = true)
		{
			string text = "";
			string text2 = "";
			switch (modifyType)
			{
				case EStatModifyType.Addition:
					value *= 100f;
					text = "%";
					break;
				case EStatModifyType.Multiplication:
					if (addOneToMultiplication)
					{
						value += 1f;
					}
					text = "x";
					break;
				case EStatModifyType.Flat:
					switch (stat)
					{
						case EStat.Armor:
						case EStat.Evasion:
						case EStat.Lifesteal:
						case EStat.CritChance:
						case EStat.CritDamage:
						case EStat.FallDamageReduction:
						case EStat.Luck:
						case EStat.Difficulty:
							value *= 100f;
							text = "%";
							break;
						default:
							if (value >= 0f)
							{
								text2 = "+";
							}
							break;
					}
					break;
			}
			value = (float)Math.Round(value, 2);
			if (!usePrefix)
			{
				text2 = "";
			}
			if (text == "x")
			{
				return text2 + MyStringUtil.ShowOnlyDecimals(value) + text;
			}
			if (Math.Round(value, 1) % 1.0 == 0.0)
			{
				return string.Format("{0}{1:N0}{2}", text2, value, text);
			}
			return string.Format("{0}{1:N1}{2}", text2, value, text);
		}

		public static string GetWeaponModificationString(EStatModifyType modifyType, EStat stat, float value, bool addOneToMultiplication = true)
		{
			if (stat == EStat.DurationMultiplier)
			{
				return MyStringUtil.ShowOnlyDecimals((float)Math.Round(value, 2)) + "s";
			}
			if (stat == EStat.KnockbackMultiplier || stat == EStat.ProjectileSpeedMultiplier)
			{
				return string.Format("{0:N1}", value);
			}
			return GetModificationString(modifyType, stat, value, addOneToMultiplication: true, usePrefix: false);
		}

		private static string ModifyStatName(string statName, EWeapon eWeapon)
		{
			return statName;
		}

		public static float GetRarityValue(float value, ERarity rarity, int decimals = 2)
		{
			return (float)Math.Round(value * Rarity.GetMultiplier(rarity), decimals);
		}

		public static EStatCategory GetStatCategory(EStat eStat)
		{
			switch (eStat)
			{
				case EStat.MaxHealth:
				case EStat.HealthRegen:
				case EStat.Shield:
				case EStat.Thorns:
				case EStat.Armor:
				case EStat.Evasion:
				case EStat.Evolve:
				case EStat.DamageReductionMultiplier:
				case EStat.DamageCooldownMultiplier:
					return EStatCategory.Defensive;
				case EStat.SizeMultiplier:
				case EStat.DurationMultiplier:
				case EStat.ProjectileSpeedMultiplier:
				case EStat.DamageMultiplier:
				case EStat.AttackSpeed:
				case EStat.Projectiles:
				case EStat.Lifesteal:
				case EStat.CritChance:
				case EStat.CritDamage:
				case EStat.FireDamage:
				case EStat.IceDamage:
				case EStat.LightningDamage:
				case EStat.EliteDamageMultiplier:
				case EStat.KnockbackMultiplier:
				case EStat.BurnChance:
				case EStat.FreezeChance:
				case EStat.ProjectileBounces:
					return EStatCategory.Offensive;
				case EStat.MoveSpeedMultiplier:
				case EStat.JumpHeight:
				case EStat.FallDamageReduction:
				case EStat.Slam:
				case EStat.ExtraJumps:
					return EStatCategory.Movement;
				case EStat.PickupRange:
				case EStat.Luck:
				case EStat.GoldIncreaseMultiplier:
				case EStat.XpIncreaseMultiplier:
				case EStat.ChestIncreaseMultiplier:
				case EStat.ChestPriceMultiplier:
				case EStat.ShopPriceReduction:
				case EStat.Holiness:
				case EStat.Wickedness:
				case EStat.Difficulty:
				case EStat.EliteSpawnIncrease:
				case EStat.PowerupBoostMultiplier:
				case EStat.PowerupChance:
					return EStatCategory.Utility;
				default:
					MyLogger.Log("Stat has not been categorized by idot developer: " + eStat);
					return EStatCategory.Null;
			}
		}
	}
}
