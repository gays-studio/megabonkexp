using Assets.Scripts.Game.Other;
using Assets.Scripts._Data.MapsAndStages;
using Cpp2IlInjected;
using UnityEngine;

public class MenuVisuals : MonoBehaviour
{
	public Terrain terrain;

	public GrassChunkManager grassRenderer;

	public StageData defaultStageVisuals;

	public MapData defaultMapVisuals;

	public AudioClip dungeonAmbience;

	public GameObject general;

	public GameObject dungeon;

	private StageData currentStageData;

	public Transform camera;

	public GameObject particles;

	public GameObject forestBg;

	public GameObject desertBg;

	public Light sunLight;

	public AudioSource ambience;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23429C2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2342AD2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnRunConfigChanged(RunConfig runConfig)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2342BAD) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2343020) is corrupt (Method is non-static but don't have an instance) and cannot be created as IL.");
	}

	private void StartDelayed()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x234305D) is corrupt (Method is non-static but don't have an instance) and cannot be created as IL.");
	}

	public void Set(MapData mapData, StageData stageData, EMap map)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2342C72) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
