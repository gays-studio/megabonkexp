using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assets.Scripts.Actors.Player;
using Cpp2IlInjected;
using UnityEngine;

public class GameManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDoDeathAnimation_003Ed__41 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private float _003CanimationTime_003E5__2;

		private float _003Ctime_003E5__3;

		private Transform _003CplayerTransform_003E5__4;

		private Vector3 _003CrotationPoint_003E5__5;

		private Vector3 _003CrotationAxis_003E5__6;

		private Quaternion _003CinitialRotation_003E5__7;

		private Vector3 _003CradiusVector_003E5__8;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2340964) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23409B4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CDoDeathAnimation_003Ed__41(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234045B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2340980) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public LayerMask whatIsGround;

	public LayerMask whatIsProjectileRaycast;

	public LayerMask whatIsEnemy;

	public LayerMask whatIsObjects;

	public LayerMask whatIsPlayer;

	public LayerMask whatIsGroundAndObjects;

	public LayerMask whatIsCameraCollision;

	public LayerMask whatIsBlockingRails;

	public LayerMask whatIsProjectileObstruction;

	private float gameTimer;

	public static GameManager Instance;

	public static Action A_StageStarted;

	public static Action A_RunStarted;

	public static Action A_GameOver;

	public MyPlayer player;

	public PlayerCamera playerCamera;

	public UiManager uiManager;

	public int bossCurses;

	private bool inited;

	private bool hasSetMapDifficulty;

	private float nextGetStageTime;

	private float getMaxStageTimeInterval;

	private float lastFoundStageTime;

	public static Action A_DungeonStarted;

	public static Action A_DungeonEnded;

	private bool isPlaying;

	public bool cutscene;

	public bool isGameOver
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x233F633) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public bool isCrypt
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x233F873) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public bool isDungeonTimerStarted
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x233F893) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public float dungeonTimeToComplete
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x233F8B5) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public bool isDungeonOvertime
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x233F8D3) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public int cryptIndex
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x233F8F6) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	private void Awake()
	{
		TryInit();
	}

	private void TryInit()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x233E71B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnPlayerInit(PlayerInventory inventory)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x233EAB6) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void CreateInstances()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x233EBF0) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public float GetStageTimeMax()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x233ED10) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x233EFA6) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x233F0D7) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x233F3C7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public PlayerMovement GetPlayerMovement()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2336AE3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public MyPlayer GetPlayer()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23371F4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public float GetAliveTime()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x233F625) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public PlayerInventory GetPlayerInventory()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2338350) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDied()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x233F673) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void OnTeleportAway()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x233F760) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CDoDeathAnimation_003Ed__41))]
	private IEnumerator DoDeathAnimation()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x233F717) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public bool IsFinalSwarm()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233F820) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void StartDungeon(float timeToComplete)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x233F9AA) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void StopDungeon()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x233FBC5) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void StartDungeonTimer()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x233FDC4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void ResumeEnemyGroundCollision()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233F320) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void StartDungeonOvertime()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x233F4E0) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static float GetViewDistance()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x233FDD8) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
	}

	public static float GetViewDistanceSqr()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x233FDE8) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
	}

	public static float GetEnemyTeleportDistance()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x233FDF8) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
	}

	public static float GetEnemyTeleportDistanceSqr()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x233FE08) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
	}

	public bool IsTimeFreeze()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x233FE2B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public bool IsPlaying()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x233FEF6) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public bool IsFinalBossDead()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x233FF1B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void StartPlaying()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2340020) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public bool HasEnteredBossRoom()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2340053) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnStageBossDied()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234021A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public GameManager()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23403C0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
