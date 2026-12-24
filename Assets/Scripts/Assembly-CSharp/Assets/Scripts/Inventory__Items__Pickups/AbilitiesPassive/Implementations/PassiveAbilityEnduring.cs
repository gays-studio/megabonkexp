using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityEnduring : PassiveAbility
	{
		private float sizePerLevel;

		private float maxSize;

		private float damageMultiplierPerFrozenEnemy;

		private float maxDamageFromFrozenEnemies;

		private int lastNumFrozenEnemies;

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22AB152) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void OnStageStarted()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22AB2FB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22AB3A6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnLevelup(int level)
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x22AB499) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AB5A7) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Enduring;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AB7A9) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public PassiveAbilityEnduring()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22A87C4) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
