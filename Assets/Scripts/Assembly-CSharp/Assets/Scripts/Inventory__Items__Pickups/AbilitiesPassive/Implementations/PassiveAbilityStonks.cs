using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityStonks : PassiveAbility
	{
		private float goldIncreasePerLevel;

		private float damageIncreasePer1000Gold;

		private float damagePer1000Gold_First10k;

		private float damagePer1000Gold_First200k;

		private float damagePer1000Gold_First1m;

		private float damagePer1000Gold_After1m;

		private float nextUpdateTime;

		private float updateCooldown;

		private float lastValue;

		public override void Init()
		{
			PlayerXp.A_LevelUp += OnLevelup;
		}

		private float GetDamage()
		{
			float gold = MyPlayer.Instance.inventory.gold;
			float num = 0f;
			if (gold > 1000000f)
			{
				num += (gold - 1000000f) / 1000f * damagePer1000Gold_After1m;
				gold = 1000000f;
			}
			if (gold > 200000f)
			{
				num += (gold - 200000f) / 1000f * damagePer1000Gold_First1m;
				gold = 200000f;
			}
			if (gold > 10000f)
			{
				num += (gold - 10000f) / 1000f * damagePer1000Gold_First200k;
				gold = 10000f;
			}
			return num + gold / 1000f * damagePer1000Gold_First10k;
		}

		public override void Tick()
		{
			if (!(MyTime.time < nextUpdateTime))
			{
				nextUpdateTime = MyTime.time + updateCooldown;
				float damage = GetDamage();
				if (!(Mathf.Abs(lastValue - damage) < 0.02f))
				{
					StatModifier statModifier = new StatModifier
					{
						modification = damage,
						stat = EStat.DamageMultiplier,
						modifyType = EStatModifyType.Addition
					};
					SetStat(statModifier);
					lastValue = damage;
				}
			}
		}

		private void OnLevelup(int level)
		{
			StatModifier statModifier = new StatModifier
			{
				modification = (float)level * goldIncreasePerLevel,
				stat = EStat.GoldIncreaseMultiplier,
				modifyType = EStatModifyType.Flat
			};
			SetStat(statModifier);
		}

		public override void Cleanup()
		{
			PlayerXp.A_LevelUp -= OnLevelup;
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Stonks;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.GoldIncreaseMultiplier) ?? "");
			dictionary.Add("value1", $"{goldIncreasePerLevel * 100f}%");
			dictionary.Add("damage", LocalizationUtility.GetStatName(EStat.DamageMultiplier));
			dictionary.Add("gold", LocalizationUtility.GetLocalizedString("Other", "GOLD"));
			return localizedString.GetLocalizedString(dictionary);
		}

		public PassiveAbilityStonks()
		{
			goldIncreasePerLevel = 0.01f;
			damageIncreasePer1000Gold = 0.1f;
			damagePer1000Gold_First10k = 0.2f;
			damagePer1000Gold_First200k = 0.085f;
			damagePer1000Gold_First1m = 0.06f;
			damagePer1000Gold_After1m = 0.035f;
			updateCooldown = 1f;
			lastValue = -1f;
		}
	}
}
