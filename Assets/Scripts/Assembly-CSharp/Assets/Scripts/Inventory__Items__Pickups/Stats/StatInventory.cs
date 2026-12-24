using System;
using System.Collections.Generic;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
	public class StatInventory
	{
		public Dictionary<EStat, List<StatModifier>> permanentChanges;

		public Dictionary<EStat, List<TemporaryStat>> temporaryChanges;

		public Dictionary<string, StatModifier> movingStats;

		public static Action<EStat> A_StatsChanged;

		private HashSet<EStat> refreshStats;

		public void ChangeStat(StatModifier stat, bool permanent, float timeout, bool addToShrineLog)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227A448) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void ChangeMovingStat(string name, StatModifier statModifier)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x227A80F) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void RemoveMovingStat(string name)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x227A8A0) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void Tick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x227AAD6) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public StatInventory()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x227B241) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
