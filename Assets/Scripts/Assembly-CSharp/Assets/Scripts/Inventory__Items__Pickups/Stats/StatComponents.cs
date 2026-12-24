using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
	public class StatComponents
	{
		public bool hasModifications;

		public float baseValue
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x227A255) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float additiveValue
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x227A275) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float multiplicativeValue
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x227A295) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public void Recycle()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x227A2B0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void SetValues(float baseValues, float additiveValues, float multiplicativeValues)
		{
		}

		public float GetFinalValue(StatComponents other)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227A2D4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void AddMultiplier(float value)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x227A310) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void AddAdditive(float value)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x227A320) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void AddFlat(float value)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x227A330) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
