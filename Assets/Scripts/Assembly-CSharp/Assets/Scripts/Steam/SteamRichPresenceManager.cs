using Cpp2IlInjected;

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
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22214EC) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static void MainMenuOpened()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222170C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public static void UpdateDisplayInGame()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2221C0F) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public static string GetPlayerLevel()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2221EB6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void Update()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2222358) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private static void UpdateTimer()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222241B) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private static void CheckUpdateLevel()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2222529) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private static void CheckUpdateStage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2222672) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void SetKeyValue(string key, string value)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22217FA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static string GetCharacter()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2221F60) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static ECharacter GetEnumCharacter()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22227FB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static string GetMapString()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2221FC5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static string GetTime()
		{
			throw new AnalysisFailedException("Writing IL for DivideRegByGlobalAction is not implemented.");
		}

		public static string GetRandomMenuStatus()
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x2221924) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}

		private static void Refresh()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222292C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public static void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22229DC) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
