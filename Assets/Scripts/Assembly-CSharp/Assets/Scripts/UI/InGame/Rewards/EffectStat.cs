using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.UI.InGame.Rewards.Effects;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.UI.InGame.Rewards
{
	[Serializable]
	public class EffectStat
	{
		public EEncounterEffect effectType;

		public StatModifier statModifier;

		public bool permanent;

		public float duration;

		public float value;

		public bool isPositiveEffect;

		public string GetDescription()
		{
			string color = GetColor();
			switch (effectType)
			{
			case EEncounterEffect.StatChange:
				return GetStatDescription(color);
			case EEncounterEffect.EGold:
			{
				if (value >= 0f)
				{
					Dictionary<string, string> keys = new Dictionary<string, string>
					{
						{ "gold_icon", "<size=110%><sprite name=gold></size>" },
						{
							"gold_amount",
							GetValue().ToString() ?? ""
						}
					};
					return LocalizationUtility.GetLocalizedString("Game_Ui", "SHRINE_GREEDY_GOLD", keys);
				}
				string text = StatUtility.EncapsulateNumber(value, color);
				return "Lose " + text + " gold";
			}
			case EEncounterEffect.EHealth:
			{
				string text2 = StatUtility.EncapsulateNumber(value * 100f + "%", color);
				return ((value >= 0f) ? "Heal " : "Lose ") + text2 + " HP of max HP";
			}
			case EEncounterEffect.StatChangeBalanceShrine:
			{
				string tooltipString = Tooltip.GetTooltipString(statModifier.stat, "#ffe88a");
				if (statModifier.modification >= 1f)
				{
					return "Double " + tooltipString + " <color=green>(+2.0x)</color>";
				}
				return "Halve " + tooltipString + " <color=red>(-0.5x)</color>";
			}
			default:
				return "No description defined u oh";
			}
		}

		private float GetValue()
		{
			if (effectType == EEncounterEffect.EGold)
			{
				return Mathf.Max((float)MoneyUtility.GetChestPrice() * value);
			}
			return value;
		}

		private string GetStatDescription(string color)
		{
			string upgradeDescriptionStat = StatUtility.GetUpgradeDescriptionStat(statModifier, color);
			if (permanent)
			{
				return upgradeDescriptionStat ?? "";
			}
			return $"{upgradeDescriptionStat} for {duration} seconds";
		}

		public string GetShortDescription()
		{
			string color = GetColor();
			switch (effectType)
			{
			case EEncounterEffect.StatChange:
				return StatUtility.EncapsulateNumber(StatUtility.GetModificationString(statModifier), color) + " " + EnumUtility.EnumToReadable(statModifier.stat);
			case EEncounterEffect.EGold:
			case EEncounterEffect.EHealth:
				return "";
			default:
				return "No description defined u oh";
			}
		}

		public string GetEffectNumber()
		{
			string color = GetColor();
			if (effectType == EEncounterEffect.StatChange)
			{
				return StatUtility.EncapsulateNumber(StatUtility.GetModificationString(statModifier), color) ?? "";
			}
			return "";
		}

		public string GetEffectName()
		{
			if (effectType == EEncounterEffect.StatChange)
			{
				return EnumUtility.EnumToReadable(statModifier.stat) ?? "";
			}
			return "";
		}

		public void ApplyEffect()
		{
			switch (effectType)
			{
			case EEncounterEffect.StatChange:
			case EEncounterEffect.StatChangeBalanceShrine:
				MyPlayer.Instance.inventory.statInventory.ChangeStat(statModifier, permanent, duration, addToShrineLog: true);
				break;
			case EEncounterEffect.EGold:
				MyPlayer.Instance.inventory.ChangeGold((int)GetValue());
				break;
			case EEncounterEffect.EHealth:
				HealthEffect();
				break;
			}
		}

		private string GetColor()
		{
			return MyColorUtility.GetStatTextColor(isPositiveEffect);
		}

		private void HealthEffect()
		{
			float num = (float)MyPlayer.Instance.inventory.playerHealth.maxHp * Mathf.Abs(value);
			if (value > 0f)
			{
				MyPlayer.Instance.inventory.playerHealth.Heal((int)num);
			}
			else
			{
				MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(num, 0f, Vector3.zero, ignoreShield: false, "Enemy", DcFlags.None, EDamageEffect.None, null);
			}
		}

		public bool CanApplyEffect(out string reason)
		{
			reason = "";
			if (effectType == EEncounterEffect.EHealth)
			{
				float num = (float)MyPlayer.Instance.inventory.playerHealth.maxHp * Mathf.Abs(value);
				if (value < 0f)
				{
					reason = "Not enough HP";
					return (float)MyPlayer.Instance.inventory.playerHealth.hp > num;
				}
			}
			else if (effectType == EEncounterEffect.EGold && value < 0f)
			{
				reason = "Not enough gold";
				return MyPlayer.Instance.inventory.gold >= 0f - value;
			}
			return true;
		}

		public EffectStat()
		{
			permanent = true;
			isPositiveEffect = true;
		}
	}
}
