using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory.Stats
{
	public static class PlayerStats
	{
		public static float GetStat(EStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225883D) is corrupt (Mismatched instance parameter. Expecting an instance of GameManager, actually {'stat' (function parameter, type Assets.Scripts.Menu.Shop.EStat)}) and cannot be created as IL.");
		}

		public static float GetStatRaw(EStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225948D) is corrupt (Mismatched instance parameter. Expecting an instance of GameManager, actually {'stat' (function parameter, type Assets.Scripts.Menu.Shop.EStat)}) and cannot be created as IL.");
		}

		public static StatComponents GetStatComponents(EStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22595D9) is corrupt (Mismatched instance parameter. Expecting an instance of GameManager, actually {'stat' (function parameter, type Assets.Scripts.Menu.Shop.EStat)}) and cannot be created as IL.");
		}

		public static bool HasStats()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2259732) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}
	}
}
