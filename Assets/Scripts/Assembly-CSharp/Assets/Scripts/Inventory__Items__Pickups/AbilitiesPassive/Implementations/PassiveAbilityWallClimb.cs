using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityWallClimb : PassiveAbility
	{
		private float hpPerLevel;

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B2C53) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnLevelup(int level)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B2D40) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B2E03) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Tick()
		{
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.WallClimb;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B2F68) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public PassiveAbilityWallClimb()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A8677) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
