using Assets.Scripts.Game.Other;
using Assets.Scripts._Data.MapsAndStages;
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
		MapSelectionUi.A_RunConfigChanged += OnRunConfigChanged;
	}

	private void OnDestroy()
	{
		MapSelectionUi.A_RunConfigChanged -= OnRunConfigChanged;
	}

	private void OnRunConfigChanged(RunConfig runConfig)
	{
		if (!(currentStageData == runConfig.stageData))
		{
			Set(runConfig.mapData, runConfig.stageData, runConfig.mapData.eMap);
		}
	}

	private void Start()
	{
		Set(defaultMapVisuals, defaultStageVisuals, EMap.Forest);
		Invoke("StartDelayed", 0.25f);
	}

	private void StartDelayed()
	{
		Set(defaultMapVisuals, defaultStageVisuals, EMap.Forest);
	}

	public void Set(MapData mapData, StageData stageData, EMap map)
	{
		if (stageData == null)
		{
			return;
		}
		if (particles != null)
		{
			UnityEngine.Object.Destroy(particles);
		}
		terrain.materialTemplate = stageData.triplanarMaterial;
		stageData.ApplyFogAndSky(sunLight);
		RenderSettings.fogDensity = 0.007f;
		particles = stageData.SpawnParticles();
		if (particles != null)
		{
			particles.transform.position = camera.transform.position;
			particles.transform.parent = camera;
		}
		if (stageData.grassMaterial != null && stageData.grassPerChunk > 0)
		{
			grassRenderer.Set(stageData.grassMaterial, stageData.grassPerChunk);
			grassRenderer.gameObject.SetActive(true);
		}
		ambience.clip = mapData.ambience;
		if (mapData.eMap == EMap.Graveyard)
		{
			ambience.clip = dungeonAmbience;
		}
		ambience.loop = true;
		ambience.Play();
		currentStageData = stageData;
		forestBg.SetActive(map == EMap.Forest);
		desertBg.SetActive(map == EMap.Desert);
		if (map == EMap.Forest)
		{
			RenderSettings.fogDensity = 0.007f;
		}
		else if (map == EMap.Desert)
		{
			RenderSettings.fogDensity = 0.0048f;
		}
		if (map == EMap.Graveyard)
		{
			dungeon.SetActive(true);
			general.SetActive(false);
			ambience.volume = 0.45f;
		}
		else
		{
			dungeon.SetActive(false);
			general.SetActive(true);
			ambience.volume = 0.3f;
		}
	}
}
