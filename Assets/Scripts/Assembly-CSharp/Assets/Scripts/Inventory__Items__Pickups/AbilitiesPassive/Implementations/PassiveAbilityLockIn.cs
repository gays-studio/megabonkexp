using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityLockIn : PassiveAbility
	{
		public int thornsPerLevel;

		private float maxDamage;

		private float maxDamagePerLevel;

		private float updateCooldown;

		private float nextUpdateTime;

		private float lastValue;

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22AE6DA) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AE9DD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnAegisChange(int currentAmount)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AEC3F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22AED63) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnLevelup(int level)
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x22AEEC9) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.LockIn;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AEFD8) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public PassiveAbilityLockIn()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A8B97) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
