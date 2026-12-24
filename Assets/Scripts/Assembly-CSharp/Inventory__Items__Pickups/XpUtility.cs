using UnityEngine;

namespace Inventory__Items__Pickups
{
	public class XpUtility
	{
		public static float eliteEnemyXpMultiplier = 10f;

		private static int baseXp = 5;

		private static float increaseRate = 1.065f;

		private static float exponent = 1.065f;

		public const int maxLevel = 9999;

		public static int[] xpForLevelsTable;

		public static void Init()
		{
			xpForLevelsTable = new int[10000];
			float num = 0f;
			for (int i = 1; i <= 9999; i++)
			{
				float num2 = Mathf.Pow(i, exponent) * increaseRate * (float)baseXp + (float)baseXp;
				if (i == 1)
				{
					num2 = 7f;
				}
				num += num2;
				xpForLevelsTable[i] = Mathf.RoundToInt(num);
			}
		}

		public static int XpToLevel(int xp)
		{
			for (int i = 0; i < 9999; i++)
			{
				if (xpForLevelsTable[i + 1] > xp)
				{
					return i;
				}
			}
			return 9999;
		}

		public static int XpToNextLevel(int currentXp)
		{
			return XpToNextLevelTotal(currentXp) - XpOnCurrentLevel(currentXp);
		}

		public static int XpOnCurrentLevel(int currentXp)
		{
			int lvl = XpToLevel(currentXp);
			return currentXp - LevelToXp(lvl);
		}

		public static int XpToNextLevelTotal(int currentXp)
		{
			int num = XpToLevel(currentXp);
			return LevelToXp(num + 1) - LevelToXp(num);
		}

		public static float CurrentLevelProgress(int currentXp)
		{
			return (float)XpOnCurrentLevel(currentXp) / (float)XpToNextLevelTotal(currentXp);
		}

		public static int LevelToXp(int lvl)
		{
			if (lvl < 0)
			{
				return 0;
			}
			if (lvl > 9999)
			{
				return 9999;
			}
			return xpForLevelsTable[lvl];
		}

		public static int XpTotalCurrentLevel(int xp)
		{
			return LevelToXp(XpToLevel(xp));
		}

		public static int XpTotalNextLevel(int xp)
		{
			return LevelToXp(XpToLevel(xp) + 1);
		}
	}
}
