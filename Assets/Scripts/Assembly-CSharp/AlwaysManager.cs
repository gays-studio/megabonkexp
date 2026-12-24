using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Tools;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine;

public class AlwaysManager : MonoBehaviour
{
	public SaveManager saveManager;

	public DataManager dataManager;

	public SteamManager steamManager;

	public GameObject rewiredManager;

	public GameObject eventSystem;

	public AlwaysUi alwaysUi;

	public static AlwaysManager Instance;

	public Material playerMaterialPreset;

	private int index = 73;

	private Enemy testEnemy;

	private void Awake()
	{
		if (Instance != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		Debug.Log("Playing on version " + Application.version + "\n Unity Version " + Application.unityVersion);
		JsonConvert.DefaultSettings = delegate
		{
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
			jsonSerializerSettings.Converters.Add(new StringEnumConverter());
			return jsonSerializerSettings;
		};
		saveManager.Init();
		dataManager.Load();
		steamManager.Load();
		rewiredManager.SetActive(value: true);
		eventSystem.gameObject.SetActive(value: true);
		EnemyTargeting.Init();
		XpUtility.Init();
		Progression.Init();
		MyTime.Init();
		MoneyUtility.Init();
		FxUtility.Init();
		Potato.Init();
		DebuffFactory.Init();
		InteractablesStatus.Init();
		SaveManager.Instance.Load(loadBackup: false);
	}

	private void Start()
	{
		WindowManager.RefreshCursor();
	}

	private void Update()
	{
		if (!(Instance != this))
		{
			Potato.Update();
			WindowManager.Update();
			MyTime.Update();
			MyAchievements.Update();
		}
	}

	private void FixedUpdate()
	{
		MyTime.FixedUpdate();
		ChallengesTracker.Tick();
	}

	private void OnDestroy()
	{
		if (!(Instance != this))
		{
			MyTime.Cleanup();
			Progression.Cleanup();
			MoneyUtility.Cleanup();
			FxUtility.Cleanup();
			Potato.Cleanup();
			EnemyTargeting.Cleanup();
			DebuffFactory.Cleanup();
			InteractablesStatus.Cleanup();
		}
	}
}
