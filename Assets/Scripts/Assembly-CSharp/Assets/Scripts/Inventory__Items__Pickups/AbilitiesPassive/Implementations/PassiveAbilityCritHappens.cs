using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityCritHappens : PassiveAbility
	{
		private float critChancePerLevel;

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AA7B3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Tick()
		{
		}

		private void OnLevelup(int level)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AA8B0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AA973) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.CritHappens;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AAAC8) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public PassiveAbilityCritHappens()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A8477) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
