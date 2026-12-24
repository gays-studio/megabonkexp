using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityQuantumXp : PassiveAbility
	{
		private float xpPerLevel;

		public override void Init()
		{
			PlayerXp.A_LevelUp += OnLevelup;
		}

		public override void Cleanup()
		{
			PlayerXp.A_LevelUp -= OnLevelup;
		}

		private void OnLevelup(int level)
		{
			StatModifier statModifier = new StatModifier
			{
				modification = (float)level * xpPerLevel,
				stat = EStat.XpIncreaseMultiplier,
				modifyType = EStatModifyType.Flat
			};
			SetStat(statModifier);
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.XpIncreaseMultiplier) ?? "");
			dictionary.Add("value1", $"{xpPerLevel * 100f}%");
			return localizedString.GetLocalizedString(dictionary);
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Quantum;
		}

		public override void Tick()
		{
		}

		public PassiveAbilityQuantumXp()
		{
			xpPerLevel = 0.01f;
		}
	}
}
