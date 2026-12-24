using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using Steamworks;
using UnityEngine;

namespace Assets.Scripts.Steam
{
	public static class SteamRichPresenceManager
	{
		public const string LEVEL_KEY = "lvl";

		public const string CHARACTER_KEY = "character";

		public const string MAP_KEY = "map";

		public const string TIME_KEY = "time";

		public const string MENU_STATUS_KEY = "menu_string";

		public const string DISPLAY_KEY = "steam_display";

		public const string TOKEN_MENU = "#Status_AtMainMenu";

		public const string TOKEN_INGAME = "#Status_InGame";

		private static float previousSecond;

		private static int lastSetLevel;

		private static int lastSetStage;

		public static void Init()
		{
			GameManager.A_RunStarted += UpdateDisplayInGame;
			MainMenu.A_MenuOpened += MainMenuOpened;
			SteamManager.A_UpdateComponents += Update;
		}

		private static void MainMenuOpened()
		{
			SetKeyValue("steam_display", "#Status_AtMainMenu");
			SetKeyValue("menu_string", GetRandomMenuStatus());
		}

		public static void UpdateDisplayInGame()
		{
			SetKeyValue("steam_display", "#Status_InGame");
			SetKeyValue("lvl", GetPlayerLevel());
			SetKeyValue("character", GetCharacter());
			SetKeyValue("map", "🏃" + GetMapString());
			SetKeyValue("time", GetTime());
		}

		public static string GetPlayerLevel()
		{
			if (MyPlayer.Instance?.inventory == null)
			{
				return "0";
			}
			return MyPlayer.Instance.inventory.GetCharacterLevel().ToString();
		}

		private static void Update()
		{
			if (!(GameManager.Instance == null) && !(Time.time - previousSecond < 1f))
			{
				UpdateTimer();
				CheckUpdateLevel();
				CheckUpdateStage();
				previousSecond = Time.time;
			}
		}

		private static void UpdateTimer()
		{
			if (GameManager.Instance != null)
			{
				SetKeyValue("time", GetTime());
			}
		}

		private static void CheckUpdateLevel()
		{
			if (!(MyPlayer.Instance == null) && MyPlayer.Instance.inventory != null)
			{
				int characterLevel = MyPlayer.Instance.inventory.GetCharacterLevel();
				if (characterLevel != lastSetLevel)
				{
					lastSetLevel = characterLevel;
					SetKeyValue("lvl", GetPlayerLevel());
				}
			}
		}

		private static void CheckUpdateStage()
		{
			int stageIndex = MapController.GetStageIndex();
			if (stageIndex != lastSetStage)
			{
				lastSetStage = stageIndex;
				SetKeyValue("map", "🏃" + GetMapString());
			}
		}

		private static void SetKeyValue(string key, string value)
		{
			if (!SteamFriends.SetRichPresence(key, value))
			{
				MyLogger.LogError("Failed to set rich presence. key " + key + ", value " + value);
			}
		}

		public static string GetCharacter()
		{
			return EnumUtility.EnumToReadable(GetEnumCharacter().ToString());
		}

		public static ECharacter GetEnumCharacter()
		{
			if (MyPlayer.Instance?.inventory != null)
			{
				return MyPlayer.Instance.character;
			}
			return CharacterMenu.selectedCharacter;
		}

		public static string GetMapString()
		{
			string arg = EnumUtility.EnumToReadable(MapController.currentMap.eMap.ToString());
			int num = MapController.GetStageIndex() + 1;
			return $"{arg} {num}";
		}

		private static string GetTime()
		{
			float runTimer = MyTime.runTimer;
			int num = Mathf.FloorToInt(runTimer / 60f);
			int num2 = Mathf.FloorToInt(runTimer % 60f);
			return $"{num}:{num2:00}";
		}

		public static string GetRandomMenuStatus()
		{
			string[] array = new string[15]
			{
				"im bonking",
				"help",
				"one more run",
				"im cooking",
				"doing menu things",
				"thinking...",
				"honk honk",
				"oh no",
				"oh yes",
				"a cry for help",
				"brb",
				"trust the process",
				"hmmm",
				"this is the run",
				"let me cook"
			};
			return array[UnityEngine.Random.Range(0, array.Length)];
		}

		private static void Refresh()
		{
			if (GameManager.Instance != null)
			{
				UpdateDisplayInGame();
			}
			else
			{
				MainMenuOpened();
			}
		}

		public static void OnDestroy()
		{
			GameManager.A_RunStarted -= UpdateDisplayInGame;
			MainMenu.A_MenuOpened -= MainMenuOpened;
			SteamManager.A_UpdateComponents -= Update;
			if (SteamManager.IsInitialized())
			{
				SteamFriends.ClearRichPresence();
			}
		}
	}
}
