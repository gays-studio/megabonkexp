using System.Collections.Generic;
using System.ComponentModel.Design;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts._Data.Progression;
using UnityEngine;

namespace Assets.Scripts.Utility
{
	public static class MyColorUtility
	{
		public const string white = "#ffffff";

		public static string positiveColorString = "#30e363";

		public static string negativeColorString = "#e33030";

		public static Color aegisColor = StringToColor("#ffcd29");

		public static Color weakAegisColor = StringToColor("#ffe694");

		public static Color bleedColor = StringToColor("#a6001e");

		public static Color tier1Color = StringToColor("#3EBE71");

		public static Color tier2Color = StringToColor("#177FFF");

		public static Color tier3Color = StringToColor("#FF8100");

		private static Dictionary<EStatCategory, Color> statCategoryColors = new Dictionary<EStatCategory, Color>
		{
			{
				EStatCategory.Offensive,
				StringToColor("#FF4500")
			},
			{
				EStatCategory.Defensive,
				StringToColor("#00CED1")
			},
			{
				EStatCategory.Movement,
				StringToColor("#32CD32")
			},
			{
				EStatCategory.Utility,
				StringToColor("#FFD700")
			},
			{
				EStatCategory.Coolness,
				StringToColor("#E50069")
			},
			{
				EStatCategory.Difficulty,
				StringToColor("#4008FF")
			}
		};

		private static Color hasteColor = StringToColor("#00B4FF");

		private static Color magnetColor = StringToColor("#FF7F19");

		private static Color shieldColor = StringToColor("#00FF41");

		private static Color timeFreezeColor = StringToColor("#00FF97");

		private static Color healthColor = StringToColor("#FF1800");

		private static Color rageColor = StringToColor("#FF42F0");

		private static Color stonksColor = StringToColor("#FFF814");

		private static Color newColor = StringToColor("#FFFFFF");

		private static Color commonColor = StringToColor("#4dff97");

		private static Color uncommonColor = StringToColor("#0ca7fa");

		private static Color rareColor = StringToColor("#FF00F4");

		private static Color epicColor = StringToColor("#ff2929");

		private static Color legendaryColor = StringToColor("#FFE300");

		public static Color interactOutlineColor = StringToColor("#ffd745");

		public static Color interactDisabledOutlineColor = StringToColor("#bd2222");

		public static string requirementCompletedColor = "#0ceb2d";

		public static string requirementMissingColor = "#ff6a38";

		public static Color evadeColor = Color.cyan;

		public static Color evadePhantomColor = StringToColor("#f06bff");

		public static Color critMegaColor = StringToColor("#ff6d12");

		public static Color bonkColor = StringToColor("#ff0055");

		public static Color poisonColor = StringToColor("#d063ff");

		public static Color fireColor = StringToColor("#fc9d3d");

		public static Color executeColor = StringToColor("#b50000");

		public static Color echoColor = StringToColor("#42ff91");

		public static Color bloodmarkColor = StringToColor("#ff0000");

		private static Color warningRed = StringToColor("#FF0C00");

		private static Color warningBlue = StringToColor("#4275f5");

		private static Color warningMagenta = StringToColor("#d91cff");

		private static Color warningWhite = StringToColor("#ffffff");

		private static Color warningYellow = StringToColor("#fff82b");

		private static Color easyColor = StringToColor("#CCFFD0");

		private static Color mediumColor = StringToColor("#009DFF");

		private static Color hardColor = StringToColor("#FF1027");

		private static Color cookedColor = StringToColor("#FFE000");

		private static Color rankTier1Color = StringToColor("#E7E7E7");

		private static Color rankTier2Color = StringToColor("#31FF6C");

		private static Color rankTier3Color = StringToColor("#2AC8FF");

		private static Color rankTier4Color = StringToColor("#FF25B5");

		private static Color rankTier5Color = StringToColor("#FF3928");

		private static Color rankTier6Color = StringToColor("#FFED28");

		public static void Init()
		{
		}

		public static Color GetStatCategoryColor(EStatCategory statCategory)
		{
			return statCategoryColors[statCategory];
		}

		private static Color StringToColor(string s)
		{
			ColorUtility.TryParseHtmlString(s, out var color);
			return color;
		}

		public static Color PickupToColor(EPickup ePickup)
		{
			return Color.Lerp(ePickup switch
			{
				EPickup.Health => healthColor,
				EPickup.Nuke => Color.black,
				EPickup.Time => timeFreezeColor,
				EPickup.Shield => shieldColor,
				EPickup.Rage => rageColor,
				EPickup.Haste => hasteColor,
				EPickup.Stonks => stonksColor,
				EPickup.Magnet => magnetColor,
				_ => Color.white,
			}, Color.white, 0.2f);
		}

		public static Color RarityToColor(ERarity rarity)
		{
			return rarity switch
			{
				ERarity.New => newColor,
				ERarity.Uncommon => uncommonColor,
				ERarity.Rare => rareColor,
				ERarity.Epic => epicColor,
				ERarity.Legendary => legendaryColor,
				_ => commonColor,
			};
		}

		public static Color GetRarityColorBackground(ERarity rarity)
		{
			return Color.Lerp(RarityToColor(rarity), Color.black, 0.8f);
		}

		public static Color GetRarityColorBackground(EItemRarity rarity)
		{
			return Color.Lerp(GetItemRarityColor(rarity), Color.black, 0.8f);
		}

		public static Color GetItemRarityColor(EItemRarity rarity)
		{
			return rarity switch
			{
				EItemRarity.Common => commonColor,
				EItemRarity.Rare => uncommonColor,
				EItemRarity.Epic => rareColor,
				EItemRarity.Legendary => legendaryColor,
				EItemRarity.Corrupted => Color.red,
				EItemRarity.Quest => Color.white,
				_ => Color.gray,
			};
		}

		public static Color GetDamageEffectColor(EDamageEffect effect)
		{
			return effect switch
			{
				EDamageEffect.Bonk => bonkColor,
				EDamageEffect.Megacrit => critMegaColor,
				EDamageEffect.Poison => poisonColor,
				EDamageEffect.Fire => fireColor,
				EDamageEffect.Execute => executeColor,
				EDamageEffect.Cursed => Color.gray,
				EDamageEffect.Echo => echoColor,
				EDamageEffect.Bloodmark => bloodmarkColor,
				_ => throw new CheckoutException($"Color not implemented for effect: {effect}"),
			};
		}

		public static string GetStatTextColor(bool isPositive)
		{
			if (isPositive)
			{
				return "#24ff36";
			}
			return "#ff3224";
		}

		public static Color GetRedToGreenGradient(float t)
		{
			return Color.HSVToRGB(Mathf.Lerp(0f, 1f / 3f, t), 1f, 1f);
		}

		public static Color GetHealthBarColor(EHpBarColor color)
		{
			return color switch
			{
				EHpBarColor.White => Color.white,
				EHpBarColor.Yellow => Color.yellow,
				EHpBarColor.Blue => Color.blue,
				EHpBarColor.Magenta => Color.magenta,
				_ => Color.red,
			};
		}

		public static Color GetWarningColor(EHpBarColor color)
		{
			return color switch
			{
				EHpBarColor.White => warningWhite,
				EHpBarColor.Yellow => warningYellow,
				EHpBarColor.Blue => warningBlue,
				EHpBarColor.Magenta => warningMagenta,
				_ => warningRed,
			};
		}

		public static Color GetTierColor(int tier)
		{
			return tier switch
			{
				2 => tier3Color,
				1 => tier2Color,
				_ => tier1Color,
			};
		}

		public static Color GetRankColor(int rank)
		{
			return Mathf.Min(rank / 40, 5) switch
			{
				0 => rankTier1Color,
				1 => rankTier2Color,
				2 => rankTier3Color,
				3 => rankTier4Color,
				4 => rankTier5Color,
				5 => rankTier6Color,
				_ => rankTier1Color,
			};
		}

		public static Color DifficultyToColor(EAchievementDifficulty difficulty)
		{
			return difficulty switch
			{
				EAchievementDifficulty.Easy => easyColor,
				EAchievementDifficulty.Medium => mediumColor,
				EAchievementDifficulty.Hard => hardColor,
				EAchievementDifficulty.Cooked => cookedColor,
				_ => uncommonColor,
			};
		}

		public static Color GetHexToColor(string hex)
		{
			ColorUtility.TryParseHtmlString(hex, out var color);
			return color;
		}

		public static string ColorToHex(Color color)
		{
			return ColorUtility.ToHtmlStringRGBA(color);
		}
	}
}
