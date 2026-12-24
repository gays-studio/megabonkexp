using Cpp2IlInjected;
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
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AD7A3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Tick()
		{
		}

		private void OnLevelup(int level)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x22AD8CA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22ADB63) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Gamba;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22ADC34) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public PassiveAbilityGamba()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A8A15) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
