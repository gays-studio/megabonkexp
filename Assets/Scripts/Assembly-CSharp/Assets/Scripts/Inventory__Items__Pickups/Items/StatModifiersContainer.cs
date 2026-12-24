using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{
	public class StatModifiersContainer
	{
		private Dictionary<EStatModifyType, StatModifier> statContainers;

		public void SetModifier(StatModifier statModifier)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227DD99) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public IEnumerable<StatModifier> GetModifiers()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2277584) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public StatModifiersContainer()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x227DD29) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
