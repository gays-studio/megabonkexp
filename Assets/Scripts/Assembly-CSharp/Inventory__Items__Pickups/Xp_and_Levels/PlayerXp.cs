using System;
using Cpp2IlInjected;

namespace Inventory__Items__Pickups.Xp_and_Levels
{
	public class PlayerXp
	{
		public int xp;

		public int level;

		public static float maxXpMultiplier;

		public static Action<int> A_LevelUp;

		public static Action<PlayerXp, int> A_XpAdded;

		private float leftOverXp;

		public void AddXp(int amount)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22056D0) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public int GetXpInt()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2205980) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
