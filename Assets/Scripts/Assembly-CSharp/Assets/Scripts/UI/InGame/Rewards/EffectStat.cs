using System;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.UI.InGame.Rewards.Effects;
using Cpp2IlInjected;

namespace Assets.Scripts.UI.InGame.Rewards
{
	[Serializable]
	public class EffectStat
	{
		public EEncounterEffect effectType;

		public StatModifier statModifier;

		public bool permanent;

		public float duration;

		public float value;

		public bool isPositiveEffect;

		public string GetDescription()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22146F6) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private float GetValue()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2214AD4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private string GetStatDescription(string color)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2214A43) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public string GetShortDescription()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2214C89) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public string GetEffectNumber()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2214D71) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public string GetEffectName()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2214DE4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void ApplyEffect()
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x2214E4A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private string GetColor()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22149DC) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private void HealthEffect()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2214F68) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool CanApplyEffect(out string reason)
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x22152E2) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public EffectStat()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2215310) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
