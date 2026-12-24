using System.Runtime.CompilerServices;
using Assets.Scripts.Actors;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{
	public class ItemAttackModifier
	{
		public float flatValues;

		public float additiveValues;

		public float multiplicativeValues;

		public float damageMultiplier
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x227D9E5) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public void Recycle()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x227D9D0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void Apply(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227DA04) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void AddMultiplier(float multiplier)
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x227DA20) is corrupt (FieldRead was null) and cannot be created as IL.");
		}
	}
}
