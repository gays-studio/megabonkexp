using Steamworks;
using UnityEngine;

namespace Assets.Scripts.Steam
{
	public class SteamUtility
	{
		public static Texture2D LoadAvatar(ulong steamId, int quality = 0)
		{
			int iImage = 0;
			if (quality == 0)
			{
				iImage = SteamFriends.GetSmallFriendAvatar(new CSteamID(steamId));
			}
			else if (quality == 1)
			{
				iImage = SteamFriends.GetMediumFriendAvatar(new CSteamID(steamId));
			}
			else if (quality == 2)
			{
				iImage = SteamFriends.GetLargeFriendAvatar(new CSteamID(steamId));
			}
			SteamUtils.GetImageSize(iImage, out var pnWidth, out var pnHeight);
			if (pnWidth == 0 || pnHeight == 0)
			{
				return null;
			}
			int num = (int)(pnWidth * pnHeight * 4);
			byte[] array = new byte[num];
			SteamUtils.GetImageRGBA(iImage, array, num);
			Texture2D texture2D = new Texture2D((int)pnWidth, (int)pnHeight, TextureFormat.RGBA32, mipChain: false);
			texture2D.LoadRawTextureData(array);
			texture2D.Apply();
			return FlipTexture(texture2D);
		}

		public static Texture2D FlipTexture(Texture2D original)
		{
			Texture2D texture2D = new Texture2D(original.width, original.height);
			int width = original.width;
			int height = original.height;
			for (int i = 0; i < width; i++)
			{
				for (int j = 0; j < height; j++)
				{
					texture2D.SetPixel(i, height - j - 1, original.GetPixel(i, j));
				}
			}
			texture2D.Apply();
			return texture2D;
		}
	}
}
