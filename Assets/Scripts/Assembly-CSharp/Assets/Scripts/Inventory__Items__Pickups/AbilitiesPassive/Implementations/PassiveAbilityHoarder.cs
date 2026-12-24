using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityHoarder : PassiveAbility
	{
		private float hoverFallSpeed;

		private float spawnIntervalStartSeconds;

		private float spawnIntervalEndSeconds;

		private float spawnIntervalIncreasePerDrop;

		private float spawnIntervalSeconds;

		private float currentTimer;

		private int accumulatedTicks;

		private int maxAccumulatedTicks;

		private float lastAccumulatedTime;

		public override void Cleanup()
		{
		}

		public override void Init()
		{
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x22ADCCE) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		private void MovementTick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22AE12C) is corrupt (Mismatched instance parameter. Expecting an instance of PauseUi, actually {'this' (function parameter, type Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations.PassiveAbilityHoarder)}) and cannot be created as IL.");
		}

		private void ChestTick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22ADDC0) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Hoarder;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AE54F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public PassiveAbilityHoarder()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A8DE2) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
