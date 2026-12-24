using System;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;
using UnityEngine;

namespace Inventory__Items__Pickups.Xp_and_Levels
{
	public class PlayerXp
	{
		public int xp;

		public int level;

		public static float maxXpMultiplier = 10f;

		public static Action<int> A_LevelUp;

		public static Action<PlayerXp, int> A_XpAdded;

		private float leftOverXp;

		public void AddXp(int amount)
		{
			float num = Mathf.Clamp(PlayerStats.GetStat(EStat.XpIncreaseMultiplier), 0f, maxXpMultiplier) * (float)amount;
			int num2 = Mathf.FloorToInt(num);
			leftOverXp += num - (float)num2;
			int num3 = Mathf.FloorToInt(leftOverXp);
			if (num3 > 0)
			{
				num2 += num3;
				leftOverXp -= num3;
			}
			xp += num2;
			A_XpAdded?.Invoke(this, num2);
			int num4 = XpUtility.XpToLevel(xp);
			if (num4 > level)
			{
				level = num4;
				A_LevelUp?.Invoke(level);
			}
		}

		public int GetXpInt()
		{
			return Mathf.FloorToInt(xp);
		}
	}
}
