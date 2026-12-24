using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.InGame.Rewards;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Upgrades
{
	public class EncounterUtility
	{
		public static List<EStat> upgradableStatsShrines;

		public static List<EStat> upgradableStatsChaosAndGamble;

		private static List<EStat> upgradableStatsBalanceShrine;

		public static List<EStat> GetRandomStats(int amount)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2271074) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static List<EStat> GetRandomStatsChaosAndGamble(int amount)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2271294) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static List<EStat> GetRandomStatsBalanceShrine(int amount)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22714B4) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static List<EncounterOffer> GetRandomStatOffers(int amount, bool forceLegendary = false, bool useShrineStats = true)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2271731) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static List<EncounterOffer> GetBalanceShrineOffers(int amount)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2271DA7) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private static float GetRandomStatValue(EStat stat, out EStatModifyType type)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x2271BF9) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static EncounterUtility()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2272135) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
