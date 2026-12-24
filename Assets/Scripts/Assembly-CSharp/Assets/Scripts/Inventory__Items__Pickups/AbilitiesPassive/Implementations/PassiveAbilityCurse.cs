using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityCurse : PassiveAbility
	{
		private float difficultyChancePerLevel;

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AAC73) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Tick()
		{
		}

		private void OnLevelup(int level)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AAD70) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AAE33) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Curse;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AAF88) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public PassiveAbilityCurse()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A8B17) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
