using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Menu.Shop.Rank
{
	public static class Ranks
	{
		public const int maxRank = 240;

		public const int numRankTiers = 6;

		public const int numRanksPerTier = 40;

		public static void GetRankTextures(int rank, out Texture frame, out Texture rankIcon, out Color rankColor, out Color frameColor)
		{
			rank = Mathf.Clamp(rank, 0, 240);
			int num = rank % IconManager.Instance.rankIcons.Length;
			rankIcon = IconManager.Instance.rankIcons[num];
			frame = IconManager.Instance.rankFrameIcon;
			frameColor = MyColorUtility.GetRankColor(rank);
			rankColor = Color.Lerp(frameColor, Color.white, 0.6f);
		}
	}
}
