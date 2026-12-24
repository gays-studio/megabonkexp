using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityVampire : PassiveAbility
	{
		private float lifestealPerLevel;

		public override void Init()
		{
			PlayerXp.A_LevelUp += OnLevelup;
		}

		public override void Tick()
		{
		}

		private void OnLevelup(int level)
		{
			StatModifier statModifier = new StatModifier
			{
				modification = (float)level * lifestealPerLevel,
				stat = EStat.Lifesteal,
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
			return EPassive.Warrior;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.Lifesteal) ?? "");
			dictionary.Add("value1", $"{lifestealPerLevel * 100f}%");
			return localizedString.GetLocalizedString(dictionary);
		}

		public PassiveAbilityVampire()
		{
			lifestealPerLevel = 0.01f;
		}
	}
}
