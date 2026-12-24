using Cpp2IlInjected;

namespace Inventory__Items__Pickups
{
	public class XpUtility
	{
		public static float eliteEnemyXpMultiplier;

		private static int baseXp;

		private static float increaseRate;

		private static float exponent;

		public const int maxLevel = 9999;

		public static int[] xpForLevelsTable;

		public static void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x2204BF5) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}

		public static int XpToLevel(int xp)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x2204ED7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static int XpToNextLevel(int currentXp)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2204F4B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static int XpOnCurrentLevel(int currentXp)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2205164) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static int XpToNextLevelTotal(int currentXp)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2204F98) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float CurrentLevelProgress(int currentXp)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x220536B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static int LevelToXp(int lvl)
		{
			throw new AnalysisFailedException("A branch target was null.");
		}

		public static int XpTotalCurrentLevel(int xp)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22053B4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static int XpTotalNextLevel(int xp)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2205504) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
