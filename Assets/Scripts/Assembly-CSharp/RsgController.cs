using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Unity.AI.Navigation;
using UnityEngine;

public class RsgController : MonoBehaviour
{
	public enum EDungeonType
	{
		Normal = 0,
		BossDungeon = 1
	}

	[CompilerGenerated]
	private sealed class _003CGenerateMap_003Ed__41 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public RsgController _003C_003E4__this;

		private Stopwatch _003Ctimer_003E5__2;

		private float _003ClowestCordsHeight_003E5__3;

		private int _003CmaxPieces_003E5__4;

		private int _003CnumPieces_003E5__5;

		private int _003Ccollisions_003E5__6;

		private int _003CmaxCollisions_003E5__7;

		private int _003ClookAhead_003E5__8;

		private RsgPiece _003Cprevious_003E5__9;

		private RsgPiece _003CpieceBeforeLookahead_003E5__10;

		private List<RsgPiece> _003ClookaheadPieces_003E5__11;

		private int _003Cj_003E5__12;

		private int _003Ck_003E5__13;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x234A894) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x234A8E4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CGenerateMap_003Ed__41(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23494E1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x234A8B0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public bool combineColliderMesh;

	public NavMeshSurface navmeshSurface;

	public GameObject[] prefabs;

	public GameObject roomStart;

	public GameObject roomEnd;

	public GraveyardBossRoom roomBoss;

	private float generationDelay;

	private static ConsistentRandom random;

	public static int seed;

	public static Action<float> A_GenerationFinished;

	private static int customSeed;

	private float extraTime;

	private float extraTimeBoss;

	public static RsgController Instance;

	public int testSeed;

	private EDungeonType dungeonType;

	public static bool isCurrentMapRandomSeed;

	private float totalTraversalTime;

	private RsgPiece previousPiece;

	private List<RsgPiece> allPieces;

	private List<Bounds> bounds;

	private int mapLength;

	public int minPieces;

	public int maxPieces;

	private Vector3 startPosition;

	public GameObject combinedColliderMesh;

	private bool HasCustomSeed
	{
		get
		{
			throw new AnalysisFailedException("An action of type NotEqualRegisterSetAction at (0x2346FA3) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}
	}

	public RsgStart rsgStart
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2347644) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2347654) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}

	public InteractableCryptLeave rsgEnd
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2347667) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
			throw new AnalysisFailedException("No IL was generated.");
		}
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2346E99) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public static void SetCustomSeed(int seed)
	{
	}

	private bool CanUseCustomSeed()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2346FFD) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void Generate(int newSeed, EDungeonType dungeonType, out float traversalTime)
	{
		throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x234701E) is corrupt (Local local4 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
	}

	private int FindMapLength()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23476A1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void ClearMap()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23477AB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CGenerateMap_003Ed__41))]
	private IEnumerator GenerateMap()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23475FD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void MirrorPiece(RsgPiece piece)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2347984) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void ReversePiece(RsgPiece piece)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2347A46) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool BoundsOverlap(RsgPiece piece)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2347BCA) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void BoundsAdd(RsgPiece piece)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2347FCC) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void GetNextTransform(RsgPiece piece, out Vector3 pos, out Quaternion rotation)
	{
		throw new AnalysisFailedException("An action of type RegToFieldAction at (0x23480BD) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void CombineMeshes(List<RsgPiece> allPieces)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2348329) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public static void AutoWeld(Mesh mesh, float threshold)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2348CE2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDrawGizmos()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2349150) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public RsgController()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23492B2) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static RsgController()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x234935E) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
