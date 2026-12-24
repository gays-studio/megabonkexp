using System;
using System.Collections.Generic;
using Assets.Scripts._Data.MapsAndStages;
using Cpp2IlInjected;

namespace Assets.Scripts.Saves___Serialization.Progression
{
	[Serializable]
	public class MenuMeta
	{
		public EMap lastSelectedMap;

		public Dictionary<EMap, MapProgress> mapsProgress;

		private int numRunsForUnlocks;

		private int numRunsForLeaderboards;

		private int numRunsForQuests;

		private int numRunsForQuickQuests;

		private int numRunsForShop;

		public bool hasVisitedUnlocks;

		public bool hasVisitedQuests;

		public bool hasVisitedShop;

		public bool HasMenuUnlocks()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222F066) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type Assets.Scripts.Saves___Serialization.Progression.MenuMeta)}) and cannot be created as IL.");
		}

		public bool HasMenuQuests()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222F306) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type Assets.Scripts.Saves___Serialization.Progression.MenuMeta)}) and cannot be created as IL.");
		}

		public bool HasMenuShop()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222F3A6) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type Assets.Scripts.Saves___Serialization.Progression.MenuMeta)}) and cannot be created as IL.");
		}

		public bool HasQuickQuests()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222F446) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type Assets.Scripts.Saves___Serialization.Progression.MenuMeta)}) and cannot be created as IL.");
		}

		public bool HasLeaderboards()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222F4B4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public MapProgress GetMapProgress(EMap map)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222F669) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private void VerifyMap(EMap map)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222F6D4) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void SetTier(EMap map, int tier)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222F777) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void SetTierCompletion(EMap map, int tier)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222F7E6) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public int GetLastSelectedTier(EMap map)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222F893) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public bool IsTierCompleted(EMap map, int tier)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222F927) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public int GetHighestCompletedTier(EMap map)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222FA20) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public MenuMeta()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x222C5AF) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
