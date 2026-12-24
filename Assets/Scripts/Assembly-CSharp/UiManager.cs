using Assets.Scripts.Managers;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Debug;
using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using UnityEngine;

public class UiManager : MonoBehaviour
{
	public DeathScreen deathScreen;

	public ScoreUi scoreUi;

	public EncounterWindows encounterWindows;

	public MapTitle mapTile;

	public PauseUi pause;

	public ShrineLogs shrineLogs;

	public ObjectiveArrow objectiveArrow;

	public AlertUi alertUi;

	public ServerFeed feed;

	public ObjectiveUi objective;

	public ColorFilterUI colorFilterUi;

	public GameObject hud;

	public CinematicBars cinematicBars;

	private bool inited;

	public static UiManager Instance;

	public CanvasGroup hudGroup;

	private void Awake()
	{
		TryInit();
	}

	private void Start()
	{
		RefreshHud();
		UiUtility.RebuildUi(base.transform);
	}

	public void TryInit()
	{
		if (!inited)
		{
			inited = true;
			if (Instance != null)
			{
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			Instance = this;
			hud.SetActive(false);
			if (MapController.IsFirstStage())
			{
				ShrineLogs.Reset();
			}
			SpawnPlayerPortal.A_PortalOpen += OnPortalOpen;
			SpawnPlayerPortal.A_PortalClosed += OnPortalClose;
			CurrentSettings.A_SettingUpdated += OnSettingUpdated;
		}
	}

	private void Update()
	{
		if ((!(DebugConsole.Instance != null) || !DebugConsole.Instance.IsActive()) && ((pause.gameObject.activeInHierarchy && MyInputManager.GetButtonDown(MyInputManager.UICancel)) || MyInputManager.GetButtonDown(MyInputManager.UIAbort)))
		{
			pause.Toggle();
		}
	}

	private void RefreshHud()
	{
		if (SaveManager.Instance?.config?.cfGameSettings != null)
		{
			hudGroup.alpha = ((SaveManager.Instance.config.cfGameSettings.show_hud == 1) ? 1 : 0);
		}
	}

	private void OnDestroy()
	{
		SpawnPlayerPortal.A_PortalOpen -= OnPortalOpen;
		SpawnPlayerPortal.A_PortalClosed -= OnPortalClose;
		CurrentSettings.A_SettingUpdated -= OnSettingUpdated;
	}

	private void OnSettingUpdated(string settingName, object oldValue, object newValue)
	{
		if (!(settingName != "show_hud"))
		{
			RefreshHud();
		}
	}

	private void OnPortalOpen()
	{
		hud.SetActive(false);
	}

	private void OnPortalClose()
	{
		hud.SetActive(true);
	}
}
