using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning.New.Timelines;
using Assets.Scripts.MapGeneration.ProceduralTiles;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Localization;

[CreateAssetMenu(menuName = "Me/Mapping/StageData")]
public class StageData : ScriptableObject
{
	[Header("Meta")]
	public LocalizedString localizedName;

	[Header("Meta")]
	public LocalizedString localizedDescription;

	[Header("Visuals")]
	public MapEdgeFillType mapEdgeFillType;

	public Material waterMaterial;

	public GameObject waterSplashFx;

	[Header("Grass")]
	public Material grassMaterial;

	public int grassPerChunk = 500;

	[Header("TileTextures")]
	public Material[] flatMaterials;

	public Material m_fillMiddle;

	public Material m_fillTop;

	public Material m_fillMiddleEdge;

	public Material m_fillTopEdge;

	public Material m_stairs;

	public Material triplanarMaterial;

	public GameObject particles;

	[Header("Fog And Sky")]
	public Material skybox;

	public float fogIntensity;

	public Color fogColor;

	[Header("Lighting")]
	public Color ambienceColor = new Color(0.745283f, 0.745283f, 0.745283f, 1f);

	public Color lightColor = MyColorUtility.GetHexToColor("#FFF4D6");

	public float lightIntensity = 1f;

	[Header("Gameplay")]
	public StageTimeline stageTimeline;

	public bool isWaterDamage;

	[Header("Map Generation")]
	public MapParameters mapParameters;

	public RandomMapObject[] randomMapObjects;

	public StageTilePrefabs stageTilePrefabs;

	[Header("Procedural Mesh Data")]
	public TerrainData proceduralTerrainData;

	public NoiseData proceduralNoiseData;

	public float proceduralMapScale = 1f;

	public float farClipPlane = 800f;

	[Header("Challenges")]
	public ChallengeData[] challenges;

	public string GetName()
	{
		return localizedName.GetLocalizedString();
	}

	public string GetDescription()
	{
		return localizedDescription.GetLocalizedString();
	}

	public Material GetSideMaterial(EFillType eFillType, bool useEdgeTextures = false)
	{
		if (eFillType == EFillType.Top || eFillType == EFillType.Both)
		{
			if (useEdgeTextures)
			{
				return m_fillTopEdge;
			}
			return m_fillTop;
		}
		if (useEdgeTextures)
		{
			return m_fillMiddleEdge;
		}
		return m_fillMiddle;
	}

	public Material GetTopMaterial()
	{
		return flatMaterials[UnityEngine.Random.Range(0, flatMaterials.Length)];
	}

	public void ApplyFogAndSky(Light sunLight)
	{
		RenderSettings.skybox = skybox;
		RenderSettings.ambientLight = ambienceColor;
		if (fogIntensity <= 0f)
		{
			RenderSettings.fog = false;
		}
		else
		{
			RenderSettings.fog = true;
			RenderSettings.fogDensity = fogIntensity;
			RenderSettings.fogColor = fogColor;
		}
		sunLight.color = lightColor;
		sunLight.intensity = lightIntensity;
	}

	public GameObject SpawnParticles()
	{
		if (particles != null)
		{
			return UnityEngine.Object.Instantiate(particles);
		}
		return null;
	}
}
