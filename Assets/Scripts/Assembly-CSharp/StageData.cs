using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning.New.Timelines;
using Assets.Scripts.MapGeneration.ProceduralTiles;
using Cpp2IlInjected;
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

	public int grassPerChunk;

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
	public Color ambienceColor;

	public Color lightColor;

	public float lightIntensity;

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

	public float proceduralMapScale;

	public float farClipPlane;

	[Header("Challenges")]
	public ChallengeData[] challenges;

	public string GetName()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BBD18) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public string GetDescription()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BBD38) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public Material GetSideMaterial(EFillType eFillType, bool useEdgeTextures = false)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21BBD56) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public Material GetTopMaterial()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BBD88) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void ApplyFogAndSky(Light sunLight)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BBDC3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public GameObject SpawnParticles()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BBEC6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public StageData()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21BBF3C) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
