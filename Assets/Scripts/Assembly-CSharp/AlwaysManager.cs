using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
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

	private int index;

	private Enemy testEnemy;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2333477) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2334FCB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23350A3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2335199) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2335267) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public AlwaysManager()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2335360) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
