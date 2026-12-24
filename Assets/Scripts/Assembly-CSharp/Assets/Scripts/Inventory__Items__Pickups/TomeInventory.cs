using System;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts._Data.Tomes;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups
{
	public class TomeInventory
	{
		private bool isMaxed;

		public static Action<ETome, EStat> A_TomeUpgrade;

		public Dictionary<ETome, int> tomeLevels;

		public Dictionary<EStat, HashSet<ETome>> statToTomes;

		public Dictionary<ETome, StatModifier> tomeUpgrade;

		public void AddTome(TomeData tomeData, List<StatModifier> upgradeOffer, ERarity rarity)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2261AB7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void AddMaxedTome(TomeData tomeData)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2262641) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public int GetTomeLevel(ETome tome)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22627E5) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public int GetNumTomes()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225B6F4) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private void CheckMaxed()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2261FAE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool IsMaxLevel(ETome eTome)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2262871) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public bool IsMaxed()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2262986) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public bool HasTome(ETome eTome)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2262ACF) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public TomeInventory()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2262B49) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
