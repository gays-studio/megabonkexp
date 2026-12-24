using System;
using System.IO;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves;
using Assets.Scripts.Utility;
using Newtonsoft.Json;
using Rewired;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
	private static bool USE_ENCRYPTION = true;

	private static bool TEST_SAVES = false;

	private static int settingsVersion = 1;

	private static ulong steamIdSave = 69uL;

	private const string configName = "config.json";

	private const string statsName = "stats.json";

	private const string progressionName = "progression.json";

	public const string controllersName = "controller_config.json";

	public ConfigSaveFile config;

	public StatsSaveFile stats;

	public ProgressionSaveFile progression;

	public static Action A_SavesLoaded;

	public static Action A_ProgressionSaved;

	private static string cloudDirectory = "CloudDir";

	private static string localDirectory = "LocalDir";

	private static string defaultSavesPath = "Saves";

	private static string testingSavesPath = "Saves_For_Testing";

	private static string TEST_SAVES_VERSION = "(1.0.5)";

	private const string lastSteamIdKey = "saves_last_steamid";

	public static bool loaded;

	private bool usingNoSave;

	public static SaveManager Instance { get; private set; }

	public void Init()
	{
		if (Instance != null && Instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			Instance = this;
		}
	}

	private void Awake()
	{
		Init();
	}

	private void OnDestroy()
	{
		if (!(Instance != this) && progression != null)
		{
			progression.OnDestroy();
		}
	}

	private void OnApplicationQuit()
	{
		SaveConfig();
		SaveStats();
		SaveProgression();
		MyLogger.Log("Saving on application quit");
	}

	public void SaveConfig()
	{
		if (config != null && loaded && !usingNoSave)
		{
			string serializedJson = JsonConvert.SerializeObject(config, Formatting.Indented);
			SaveTemp(serializedJson, GetConfigPath(), encrypt: false);
		}
	}

	public void SaveStats()
	{
		if (stats != null && loaded)
		{
			string serializedJson = JsonConvert.SerializeObject(stats, Formatting.Indented);
			SaveTemp(serializedJson, GetStatsPath(), encrypt: true);
		}
	}

	public void SaveProgression()
	{
		if (progression != null && loaded && !usingNoSave)
		{
			string serializedJson = JsonConvert.SerializeObject(progression, Formatting.Indented);
			SaveTemp(serializedJson, GetProgressionPath(), encrypt: true);
			A_ProgressionSaved?.Invoke();
		}
	}

	private void SaveTemp(string serializedJson, string filePath, bool encrypt)
	{
		if (encrypt)
		{
			try
			{
				serializedJson = SimpleEncryptor.Encrypt(serializedJson);
				if (string.IsNullOrEmpty(serializedJson))
				{
					throw new Exception("Encryption returned empty or null data");
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Encryption failed for '" + filePath + "': " + ex.Message);
				return;
			}
		}
		string text = filePath + ".tmp";
		string destinationBackupFileName = filePath + ".bak";
		try
		{
			using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.None))
			{
				using (StreamWriter streamWriter = new StreamWriter(fileStream))
				{
					streamWriter.Write(serializedJson);
					streamWriter.Flush();
					fileStream.Flush(flushToDisk: true);
				}
			}
			if (File.Exists(filePath))
			{
				File.Replace(text, filePath, destinationBackupFileName);
			}
			else
			{
				File.Move(text, filePath);
			}
		}
		catch (Exception arg)
		{
			Debug.LogError($"Failed to save file '{filePath}': {arg}");
		}
	}

	private static string GetDataPath()
	{
		if (TEST_SAVES)
		{
			return Path.Combine(Application.persistentDataPath, testingSavesPath + " " + TEST_SAVES_VERSION);
		}
		return Path.Combine(Application.persistentDataPath, defaultSavesPath);
	}

	private static string GetDataPathDefault()
	{
		return Path.Combine(Application.persistentDataPath, defaultSavesPath);
	}

	private static string GetCloudFolder()
	{
		return Path.Combine(GetDataPath(), cloudDirectory);
	}

	private static string GetLocalFolder()
	{
		return Path.Combine(GetDataPath(), localDirectory);
	}

	private string GetConfigPath()
	{
		return Path.Combine(GetLocalFolder(), "config.json");
	}

	private string GetStatsPath()
	{
		return Path.Combine(GetCloudFolder(), steamIdSave.ToString(), "stats.json");
	}

	private string GetProgressionPath()
	{
		return Path.Combine(GetCloudFolder(), steamIdSave.ToString(), "progression.json");
	}

	public static string GetControllersPath()
	{
		return Path.Combine(GetCloudFolder(), steamIdSave.ToString(), "controller_config.json");
	}

	public static string GetControllersDir()
	{
		return Path.Combine(GetCloudFolder(), steamIdSave.ToString());
	}

	public void Load(bool loadBackup)
	{
		if (!Load(SteamManager.steamId, loadBackup, out var failReason, out var failPath))
		{
			AlwaysManager.Instance.alwaysUi.configWarning.ShowWarning(failReason, failPath);
		}
	}

	public void LoadNoSave()
	{
		config = new ConfigSaveFile();
		progression = new ProgressionSaveFile();
		stats = new StatsSaveFile();
		config.Init();
		progression.Init();
		stats.Init();
		loaded = true;
		A_SavesLoaded?.Invoke();
		usingNoSave = true;
	}

	public bool Load(ulong steamId, bool loadBackup, out string failReason, out string failPath)
	{
		Init();
		failReason = "";
		failPath = GetCloudFolder();
		if (steamIdSave == steamId && loaded)
		{
			Debug.LogError("Tried to load more than once?");
			return false;
		}
		try
		{
			if (steamId == 0L && PlayerPrefs.HasKey("saves_last_steamid"))
			{
				steamId = ulong.Parse(PlayerPrefs.GetString("saves_last_steamid"));
			}
			if (steamId != 0L)
			{
				PlayerPrefs.SetString("saves_last_steamid", steamId.ToString());
			}
		}
		catch (Exception ex)
		{
			failReason = "Failed to load last steam id: " + ex.Message;
			return false;
		}
		steamIdSave = steamId;
		string cloudFolder = GetCloudFolder();
		string localFolder = GetLocalFolder();
		string text = Path.Combine(cloudFolder, steamIdSave.ToString());
		string text2 = GetConfigPath();
		string text3 = GetStatsPath();
		string text4 = GetProgressionPath();
		if (loadBackup)
		{
			text2 += ".bak";
			text3 += ".bak";
			text4 += ".bak";
		}
		try
		{
			string dataPath = GetDataPath();
			if (TEST_SAVES && !Directory.Exists(dataPath) && Directory.Exists(GetDataPathDefault()))
			{
				CopyDirectory(GetDataPathDefault(), dataPath);
				MyLogger.LogError("Copied default into test saves");
			}
			if (!Directory.Exists(cloudFolder))
			{
				Directory.CreateDirectory(cloudFolder);
				MyLogger.LogInBuild("Created saves path cloud: " + cloudFolder);
			}
			if (!Directory.Exists(localFolder))
			{
				Directory.CreateDirectory(localFolder);
				MyLogger.LogInBuild("Created saves path local: " + localFolder);
			}
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
				MyLogger.LogInBuild("Created user dir: " + text);
			}
		}
		catch (Exception ex2)
		{
			failReason = "Failed to create directories: " + ex2.Message;
			return false;
		}
		if (File.Exists(text2))
		{
			try
			{
				string value = File.ReadAllText(text2);
				config = JsonConvert.DeserializeObject<ConfigSaveFile>(value);
			}
			catch (Exception ex3)
			{
				failPath = GetConfigPath();
				failReason = "Failed to load config file: " + ex3.Message;
				return false;
			}
		}
		else
		{
			try
			{
				config = new ConfigSaveFile();
				SaveConfig();
			}
			catch (Exception ex4)
			{
				failPath = GetConfigPath();
				failReason = "Failed to create config file: " + ex4.Message;
				return false;
			}
		}
		if (File.Exists(text3))
		{
			try
			{
				if (!USE_ENCRYPTION && Application.isEditor)
				{
					stats = JsonConvert.DeserializeObject<StatsSaveFile>(File.ReadAllText(text3));
				}
				else
				{
					string value2 = SimpleEncryptor.Decrypt(File.ReadAllText(text3));
					stats = JsonConvert.DeserializeObject<StatsSaveFile>(value2);
				}
			}
			catch (Exception ex5)
			{
				failPath = GetStatsPath();
				failReason = "Failed to load stats file: " + ex5.Message;
				Debug.LogError("FAILED TO LOAD STATS");
				return false;
			}
		}
		else
		{
			try
			{
				stats = new StatsSaveFile();
				SaveStats();
			}
			catch (Exception ex6)
			{
				failPath = GetStatsPath();
				failReason = "Failed to create stats file: " + ex6.Message;
				return false;
			}
		}
		if (File.Exists(text4))
		{
			try
			{
				if (!USE_ENCRYPTION && Application.isEditor)
				{
					progression = JsonConvert.DeserializeObject<ProgressionSaveFile>(File.ReadAllText(text4));
				}
				else
				{
					string value3 = SimpleEncryptor.Decrypt(File.ReadAllText(text4));
					progression = JsonConvert.DeserializeObject<ProgressionSaveFile>(value3);
				}
			}
			catch (Exception ex7)
			{
				failPath = GetProgressionPath();
				failReason = "Failed to load config file: " + ex7.Message;
				Debug.LogError("FAILED TO LOAD PROGRESSION");
				return false;
			}
		}
		else
		{
			try
			{
				progression = new ProgressionSaveFile();
				SaveProgression();
			}
			catch (Exception ex8)
			{
				failPath = GetProgressionPath();
				failReason = "Failed to create progression file: " + ex8.Message;
				return false;
			}
		}
		try
		{
			config.Init();
			progression.Init();
			stats.Init();
		}
		catch (Exception ex9)
		{
			failReason = "Failed to initialize config or progression: " + ex9.Message;
			return false;
		}
		loaded = true;
		usingNoSave = false;
		A_SavesLoaded?.Invoke();
		return true;
	}

	public void NewSaveConfig()
	{
		config = new ConfigSaveFile();
		config.Init();
	}

	public void ResetAll()
	{
		NewSaveConfig();
		progression = new ProgressionSaveFile();
		progression.Init();
		stats = new StatsSaveFile();
		stats.Init();
	}

	private static void CopyDirectory(string sourceDir, string destinationDir, bool recursive = true)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(sourceDir);
		if (!directoryInfo.Exists)
		{
			throw new DirectoryNotFoundException("Source directory not found: " + sourceDir);
		}
		Directory.CreateDirectory(destinationDir);
		FileInfo[] files = directoryInfo.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			string destFileName = Path.Combine(destinationDir, fileInfo.Name);
			fileInfo.CopyTo(destFileName, overwrite: true);
		}
		if (recursive)
		{
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			foreach (DirectoryInfo directoryInfo2 in directories)
			{
				string destinationDir2 = Path.Combine(destinationDir, directoryInfo2.Name);
				CopyDirectory(directoryInfo2.FullName, destinationDir2);
			}
		}
	}

	public void SaveControllers()
	{
		Player player = MyInputManager.GetPlayer();
		if (player == null)
		{
			Debug.LogError("Can't save because player is null");
			return;
		}
		string contents = JsonConvert.SerializeObject(player.GetSaveData(userAssignableMapsOnly: true), Formatting.Indented);
		string controllersPath = GetControllersPath();
		File.WriteAllText(controllersPath, contents);
		MyLogger.LogInBuild("Saved Rewired controller config to: " + controllersPath);
	}

	public void LoadControllers()
	{
		string controllersPath = GetControllersPath();
		if (!File.Exists(controllersPath))
		{
			Debug.LogWarning("Rewired controller config not found: " + controllersPath);
			return;
		}
		try
		{
			PlayerSaveData playerSaveData = JsonConvert.DeserializeObject<PlayerSaveData>(File.ReadAllText(controllersPath));
			Player player = MyInputManager.GetPlayer();
			if (player == null)
			{
				Debug.LogError("Failed to read Controller Config because player is null");
				return;
			}
			KeyboardMapSaveData[] keyboardMapSaveData = playerSaveData.keyboardMapSaveData;
			foreach (KeyboardMapSaveData keyboardMapSaveData2 in keyboardMapSaveData)
			{
				player.controllers.maps.AddMap(keyboardMapSaveData2.controllerType, keyboardMapSaveData2.controller.id, keyboardMapSaveData2.keyboardMap);
				Debug.LogError("Loaded keyboard map");
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Failed to load Rewired controller config: " + ex.Message);
		}
	}
}
