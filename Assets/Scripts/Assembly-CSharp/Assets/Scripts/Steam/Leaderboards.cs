using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.Tools;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Tomes;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;

namespace Assets.Scripts.Steam
{
	public class Leaderboards
	{
		public static int numMaxDeatils = 64;

		public static void UploadScore(int score)
		{
			if (SaveManager.Instance != null && SaveManager.Instance.config != null && SaveManager.Instance.config.cfGameSettings.upload_score_to_leaderboard == 0)
			{
				return;
			}
			if ((UnityEngine.Object)MapController.runConfig.challenge != (UnityEngine.Object)null)
			{
				return;
			}
			int[] array = new int[numMaxDeatils];
			array[0] = (int)MapController.currentMap.eMap;
			array[1] = (int)MyPlayer.Instance.character;
			array[2] = (int)MyTime.runTimer;
			array[3] = RunStats.GetStat(EMyStat.goldEarned);
			array[4] = RunStats.GetStat(EMyStat.goldSpent);
			array[5] = RunStats.GetStat(EMyStat.chestsOpened);
			array[6] = RunStats.GetStat(EMyStat.itemsPickedUp);
			array[7] = MyPlayer.Instance.inventory.GetCharacterLevel();
			array[8] = RunStats.GetStat(EMyStat.xpGained);
			array[9] = Enemy.deaths;
			array[10] = RunStats.GetStat(EMyStat.kills);
			array[11] = RunStats.GetStat(EMyStat.eliteKills);
			int[] array2 = GenerateScoreHashNew(score, SteamManager.steamId);
			for (int i = 0; i < array2.Length; i++)
			{
				array[12 + i] = array2[i];
			}
			int[] weapons = GetWeapons();
			array[20] = weapons[0];
			array[21] = weapons[1];
			array[22] = weapons[2];
			int[] tomes = GetTomes();
			array[23] = tomes[0];
			array[24] = tomes[1];
			array[25] = tomes[2];
			array[26] = (int)Potato.dmgMin1;
			array[27] = (int)Potato.dmgMin2;
			array[28] = (int)Potato.dmgMin5;
			array[29] = (int)Potato.dmgMin10;
			array[30] = Potato.killsMinute1;
			array[31] = Potato.killsMinute2;
			array[32] = Potato.killsMinute5;
			array[33] = Potato.killsMinute10;
			array[34] = (int)Potato.totalDamageDone;
			array[35] = Potato.enemyCollisionCalls;
			array[36] = Potato.playerDamageCalls;
			array[37] = Potato.damageBlocksCount;
			array[38] = Potato.damageTakenCount;
			array[39] = Potato.totalDamageTaken;
			array[40] = (int)Potato.flags;
			array[41] = (int)(PlayerStats.GetStat(EStat.Difficulty) * 100f);
			array[42] = (int)(PlayerStats.GetStat(EStat.Luck) * 100f);
			array[43] = (int)(PlayerStats.GetStat(EStat.Armor) * 100f);
			array[44] = (int)(PlayerStats.GetStat(EStat.MoveSpeedMultiplier) * 100f);
			array[45] = (int)PlayerStats.GetStat(EStat.MaxHealth);
			array[46] = (int)(PlayerStats.GetStat(EStat.DamageMultiplier) * 100f);
			array[47] = (int)(PlayerStats.GetStat(EStat.AttackSpeed) * 100f);
			array[48] = (int)(PlayerStats.GetStat(EStat.CritChance) * 100f);
			array[49] = (int)(PlayerStats.GetStat(EStat.CritDamage) * 100f);
			array[50] = (int)(PlayerStats.GetStat(EStat.SizeMultiplier) * 100f);
			array[51] = (int)(PlayerStats.GetStat(EStat.XpIncreaseMultiplier) * 100f);
			array[52] = (int)(PlayerStats.GetStat(EStat.PickupRange) * 100f);
			array[53] = (int)PlayerStats.GetStat(EStat.Projectiles);
			array[54] = (int)(PlayerStats.GetStat(EStat.Lifesteal) * 100f);
			array[55] = (int)(PlayerStats.GetStat(EStat.GoldIncreaseMultiplier) * 100f);
			array[56] = RunStats.GetStat(EMyStat.potsBroken);
			array[57] = RunStats.GetStat(EMyStat.shrineCharge);
			array[58] = (int)MyStats.GetStat(EMyStat.runs.ToString());
			array[59] = (int)MyStats.GetStat(EMyStat.questsCompleted.ToString());
			string lbName = SteamLeaderboardsManagerNew.leaderboardKillsWeekly.lbName;
			string lbNameFriends = SteamLeaderboardsManagerNew.leaderboardKillsWeekly.lbNameFriends;
			string lbNameFriends2 = SteamLeaderboardsManagerNew.leaderboardKillsAllTime.lbNameFriends;
			bool flag = CanShowScore(SteamManager.steamId, score, array, out var _);
			bool flag2 = false;
			if (score >= 350000 && flag)
			{
				MyLogger.Log("Running assembly check for sus score");
				flag2 = Sus.Check();
				MyLogger.Log("Has sus assemblies: " + flag2);
				flag2 = false;
				string text = AppDomain.CurrentDomain.BaseDirectory ?? Application.dataPath;
				string[] array3 = new string[10]
				{
					Path.Combine(text, "MelonLoader"),
					Path.Combine(text, "patchers"),
					Path.Combine(text, "BepInExPack"),
					Path.Combine(text, "BepInEx"),
					Path.Combine(text, "Mods"),
					Path.Combine(text, "Plugins"),
					Path.Combine(text, "mod"),
					Path.Combine(text, "BepInEx", "core"),
					Path.Combine(text, "BepInEx", "plugins"),
					Path.Combine(text, "BepInEx", "patchers")
				};
				for (int j = 0; j < array3.Length; j++)
				{
					if (Directory.Exists(array3[j]))
					{
						flag2 = true;
					}
				}
			}
			MyLogger.Log("IsLegit: " + flag + ", hasSusFolder: " + flag2);
			if (flag && !flag2)
			{
				MyLogger.Log("Is legit, uploading to weekly");
				LeaderboardEntry localEntry = SteamLeaderboardsManagerNew.leaderboardKillsWeekly.localEntry;
				if (localEntry != null && localEntry.leaderboardEntry.m_nScore > score)
				{
					MyLogger.Log("Friend score is higher than this new one, not uploading to global to prevent cheaters");
				}
				else
				{
					SteamLeaderboardsManagerNew.QueueLeaderboardUpload(lbName, score, array, isFriendsLb: false);
				}
			}
			else
			{
				MyLogger.Log("Not legit, skipping weekly global lb");
			}
			SteamLeaderboardsManagerNew.QueueLeaderboardUpload(lbNameFriends, score, array, isFriendsLb: true);
			SteamLeaderboardsManagerNew.QueueLeaderboardUpload(lbNameFriends2, score, array, isFriendsLb: true);
		}

		private static int[] GetWeapons()
		{
			int[] array = new int[InventoryUtility.GetNumMaxWeaponSlots()];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = -1;
			}
			int num = 0;
			foreach (EWeapon key in MyPlayer.Instance.inventory.weaponInventory.weapons.Keys)
			{
				if (num >= array.Length)
				{
					break;
				}
				array[num] = (int)key;
				num++;
			}
			return array;
		}

		private static int[] GetTomes()
		{
			int[] array = new int[InventoryUtility.GetNumMaxTomeSlots()];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = -1;
			}
			int num = 0;
			foreach (ETome key in MyPlayer.Instance.inventory.tomeInventory.tomeLevels.Keys)
			{
				array[num] = (int)key;
				num++;
			}
			return array;
		}

		public static ECharacter GetCharacter(int[] details)
		{
			if (!IsLegitCharacter(details))
			{
				return ECharacter.Fox;
			}
			return (ECharacter)details[1];
		}

		private static bool IsLegitCharacter(int[] details)
		{
			int num = details[1];
			if (num < 0)
			{
				return false;
			}
			return num < Enum.GetValues(typeof(ECharacter)).Length;
		}

		public static bool CanShowScore(ulong steamid, int score, int[] leaderboardDetails, out string s)
		{
			s = "";
			if (SteamLeaderboardsManagerNew.IsCheater(steamid))
			{
				return false;
			}
			if (!IsLegitCharacter(leaderboardDetails))
			{
				return false;
			}
			int[] array = new int[8];
			Array.Copy(leaderboardDetails, 12, array, 0, 8);
			int[] second = GenerateScoreHashNew(score, steamid);
			if (!array.SequenceEqual(second))
			{
				int[] second2 = GenerateScoreHash(score);
				if (!array.SequenceEqual(second2))
				{
					MyLogger.Log("No acceptable hash for: " + steamid);
					return false;
				}
			}
			int num = leaderboardDetails[2];
			if (num <= 0)
			{
				return false;
			}
			int num2 = leaderboardDetails[8];
			int num3 = leaderboardDetails[10];
			int num4 = leaderboardDetails[11];
			if (num2 > (int)(((float)num4 * 10f + (float)num3) * PlayerXp.maxXpMultiplier * 3f))
			{
				return false;
			}
			int num5 = leaderboardDetails[9];
			if (num5 != num3 || num5 != score)
			{
				return false;
			}
			if (leaderboardDetails[40] != 0)
			{
				return false;
			}
			int num6 = Mathf.Max(10000, (int)Math.Min((long)num * 500L, int.MaxValue));
			if (num3 > num6)
			{
				return false;
			}
			int num7 = Mathf.Min(num / 60 + 420, 1920);
			if (leaderboardDetails[6] > num7)
			{
				return false;
			}
			s = "All checks passed";
			return true;
		}

		private static string GetSecretKey()
		{
			byte[] array = new byte[16]
			{
				146, 83, 32, 195, 186, 238, 46, 81, 165, 163,
				48, 229, 105, 162, 228, 15
			};
			for (int i = 0; i < array.Length; i++)
			{
				array[i] ^= 85;
			}
			return Encoding.UTF8.GetString(array);
		}

		private static int[] GenerateScoreHash(int score)
		{
			using (SHA256 sHA = SHA256.Create())
			{
				string s = score + GetSecretKey();
				byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(s));
				int[] array2 = new int[array.Length / 4];
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i] = BitConverter.ToInt32(array, i * 4);
				}
				return array2;
			}
		}

		private static int[] GenerateScoreHashNew(int score, ulong steamid)
		{
			using (SHA256 sHA = SHA256.Create())
			{
				string s = $"{score}:{steamid}:{GetSecretKey()}";
				byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(s));
				int[] array2 = new int[array.Length / 4];
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i] = BitConverter.ToInt32(array, i * 4);
				}
				return array2;
			}
		}
	}
}
