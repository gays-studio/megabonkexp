using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

public class MapGenerationController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CGenerateMap_003Ed__39 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MapGenerationController _003C_003E4__this;

		private Mesh _003CworldMesh_003E5__2;

		private StageData _003CstageData_003E5__3;

		private MapData _003CmapData_003E5__4;

		private Vector3 _003CworldSize_003E5__5;

		private Vector3 _003CworldCenter_003E5__6;

		private Vector3 _003CspawnPosition_003E5__7;

		private Vector3 _003CspawnDirection_003E5__8;

		private Vector3 _003CworldAreaNew_003E5__9;

		private Vector3 _003CworldCenterNew_003E5__10;

		private float _003CworldAreaMagnitude_003E5__11;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22DA154) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22DA1A4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CGenerateMap_003Ed__39(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x22D850D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22DA170) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public MapData testMapData;

	public StageData testStageData;

	public ProceduralTileGeneration proceduralTileGeneration;

	public RandomObjectPlacer randomObjectPlacer;

	public GenerateTileObjects RandomTileObjects;

	public MinimapMesh minimapMesh;

	public GameObject colliderBox;

	public GameObject spawnPortal;

	public GameObject bossPortal;

	public GameObject spawnPlatform;

	public GameObject bossPortalFinal;

	public GameObject graveyardBossPortal;

	public GameManager gameManager;

	public SpawnInteractables interactablesSpawner;

	public GrassChunkManager grassRenderer;

	public MapEdges mapEdges;

	public MeshRenderer proceduralMeshRenderer;

	public Water water;

	public GameObject proceduralMapWorldEdges;

	public MapGenerator proceduralMapMeshGenerator;

	public static Action A_GenerationComplete;

	public static Action A_PreGeneration;

	public Light sunLight;

	public static bool isGenerating;

	[Space(10f)]
	[Header("Graveyard / Crypt")]
	public GameObject cryptParent;

	public GameObject cryptExitOutside;

	public RsgController rsgController;

	public int testSeed;

	public static int mapSeed;

	public static Vector3 tileSpawnPosition
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22D82D9) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.Il2CppString) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public static Vector3 tileSpawnDir
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22D8379) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.Il2CppString) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D7CAA) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void CryptGeneration(int seed, out Vector3 spawnPos, out Vector3 spawnDir)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D7F34) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type MapGenerationController)}) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CGenerateMap_003Ed__39))]
	private IEnumerator GenerateMap()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22D7E6D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
