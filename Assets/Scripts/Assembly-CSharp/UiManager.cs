using Assets.Scripts.UI.HUD;
using Assets.Scripts.UI.InGame.Levelup;
using Cpp2IlInjected;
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
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238DCBE) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void TryInit()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238D9AC) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238DF1F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void RefreshHud()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238DCF5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x238E090) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnSettingUpdated(string settingName, object oldValue, object newValue)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238E2A5) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void OnPortalOpen()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238E2D8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnPortalClose()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238E2F8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
