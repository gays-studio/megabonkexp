using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityGamba : PassiveAbility
	{
		private float upgradeMultiplier;

		private float minMultiplier;

		private float maxMultiplier;

		private int currentLevel;

		public override void Init()
		{
			PlayerXp.A_LevelUp += OnLevelup;
		}

		public override void Tick()
		{
		}

		private void OnLevelup(int level)
		{
			while (currentLevel < level)
			{
				float num = 1f / (1f + Mathf.Pow((float)currentLevel / 50f, 1.5f)) * upgradeMultiplier;
				num = Mathf.Clamp(num, minMultiplier, maxMultiplier);
				StatModifier statModifier = EncounterUtility.GetRandomStatOffers(1, false, false)[0].effects[0].statModifier;
				statModifier.modification = StatUtility.GetRarityValue(statModifier.modification, ERarity.Common, 3) * num;
				MyPlayer.Instance.inventory.statInventory.ChangeStat(statModifier, true, 0f, false);
				if (UiManager.Instance.scoreUi.GetQueueCount() < 10)
				{
					UiManager.Instance.scoreUi.AddScore(statModifier, true, true, 1f);
				}
				currentLevel++;
			}
		}

		public override void Cleanup()
		{
			PlayerXp.A_LevelUp -= OnLevelup;
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Gamba;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			return localizedString.GetLocalizedString();
		}

		public PassiveAbilityGamba()
		{
			upgradeMultiplier = 0.75f;
			minMultiplier = 0.06f;
			maxMultiplier = 1f;
		}
	}
}
