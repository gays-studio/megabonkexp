using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityReinforced : PassiveAbility
	{
		private float armorPerLevel;

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B0173) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Tick()
		{
		}

		private void OnLevelup(int level)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B0270) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B0333) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Reinforced;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B0488) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public PassiveAbilityReinforced()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A8247) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
