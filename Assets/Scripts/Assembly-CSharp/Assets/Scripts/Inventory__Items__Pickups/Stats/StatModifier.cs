using System;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
	[Serializable]
	public class StatModifier
	{
		public EStat stat;

		public EStatModifyType modifyType;

		public float modification;

		public float GetModificationAtAmount(int amount)
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x227B325) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public float GetModificationTotal(int amount)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2277622) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override string ToString()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x227B3DE) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (4)) and cannot be created as IL.");
		}
	}
}
