using System;
using System.Runtime.CompilerServices;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Cpp2IlInjected;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
	private static bool USE_ENCRYPTION;

	private static bool TEST_SAVES;

	private static int settingsVersion;

	private static ulong steamIdSave;

	private const string configName = "config.json";

	private const string statsName = "stats.json";

	private const string progressionName = "progression.json";

	public const string controllersName = "controller_config.json";

	public ConfigSaveFile config;

	public StatsSaveFile stats;

	public ProgressionSaveFile progression;

	public static Action A_SavesLoaded;

	public static Action A_ProgressionSaved;

	private static string cloudDirectory;

	private static string localDirectory;

	private static string defaultSavesPath;

	private static string testingSavesPath;

	private static string TEST_SAVES_VERSION;

	private const string lastSteamIdKey = "saves_last_steamid";

	public static bool loaded;

	private bool usingNoSave;

	public static SaveManager Instance
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23571FB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2357299) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}

	public void Init()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23572D9) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Awake()
	{
		Init();
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2357545) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnApplicationQuit()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2357677) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public void SaveConfig()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23576B4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SaveStats()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2357784) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SaveProgression()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2357844) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SaveTemp(string serializedJson, string filePath, bool encrypt)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2357A4F) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private static string GetDataPath()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2358294) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private static string GetDataPathDefault()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2358382) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private static string GetCloudFolder()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2358424) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private static string GetLocalFolder()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23584B4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private string GetConfigPath()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235797D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private string GetStatsPath()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2358100) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private string GetProgressionPath()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23581B0) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public static string GetControllersPath()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2358550) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public static string GetControllersDir()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23585F4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void Load(bool loadBackup)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23586BB) is corrupt (Method is non-static but don't have an instance) and cannot be created as IL.");
	}

	public void LoadNoSave()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23599E5) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public bool Load(ulong steamId, bool loadBackup, out string failReason, out string failPath)
	{
		throw new AnalysisFailedException("An action of type RegToFieldAction at (0x2358861) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void NewSaveConfig()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2359DCD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void ResetAll()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2359E65) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private static void CopyDirectory(string sourceDir, string destinationDir, bool recursive = true)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2359B44) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void SaveControllers()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2359F45) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void LoadControllers()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235A186) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	static SaveManager()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x235A5CF) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
