using System;
using System.Runtime.CompilerServices;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Audio.Music;
using Cpp2IlInjected;
using MilkShake;
using UnityEngine;

public class GraveyardBossRoom : MonoBehaviour
{
	private enum ELavaState
	{
		Idle = 0,
		Rising = 1,
		UpIdle = 2,
		Lowering = 3
	}

	public Transform playerTeleportTransform;

	public Transform bossSpawnTransform;

	public InteractableGhostBossLeave interactableGhostBossLeave;

	private Enemy bossEnemy;

	private float spawnBossAtTime;

	public Light directionalLight;

	public AegisRenderer bossShields;

	public MusicTrack musicTrackBoss;

	private float timer;

	private static float darknessLightIntensityMultiplier;

	public static bool isPlayerInsideLight;

	public static Action A_BossDied;

	public BossLamp[] lamps;

	private int lampCount;

	private float lightDropFromLamps;

	private float currentLightIntensity;

	private float defaultLightIntensity;

	private Color defaultAmbientLight;

	private float bossDeadGracePeriod;

	private float bossDeadAtTime;

	public bool isBossDefeated;

	private float bdLightFadeDuration;

	private float bdLightStartFadeDelay;

	private float bdLightStartIntensity;

	private float bdLightIntensity;

	private float openGateDelay;

	private bool hasOpenedGate;

	public GraveyardBossMetalGate metalGate;

	private bool hasUsedDamageOtherThanLamps;

	public Transform lava;

	public Transform risingObjects;

	public Transform pillars;

	public AudioSource sfxRumble;

	public ShakePreset rumbleShake;

	private float lavaInterval;

	private float lavaDuration;

	private float lavaRiseTime;

	private float lavaStartTime;

	private float lavaEndTime;

	private float lavaRiseTimer;

	private Vector3 risingObjectsPositionDefault;

	private Vector3 risingObjectsPositionUp;

	private Vector3 lavaPosDefault;

	private Vector3 lavaPosUp;

	private Vector3 pillarsPosDefault;

	private Vector3 pillarsPosUp;

	private ELavaState lavaState;

	public bool isFightingBoss
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2343DC3) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public bool hasSpawnedBoss
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2343DE3) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2343EF7) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2344537) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
	}

	private void LampActivate()
	{
		RefreshLighting();
		RefreshBossArmor();
	}

	private void LampDeactivate()
	{
		RefreshLighting();
		RefreshBossArmor();
	}

	private void RefreshBossArmor()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2344D85) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void RefreshLighting()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2344AE6) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Activate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2344E60) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void BossFightOver()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2345296) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void PostBossDeadUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234550A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		CheckSpawnBoss();
		UpdateLava();
		UpdateShields();
		PostBossDeadUpdate();
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x234654E) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void CheckIfBossDead()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23465EA) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void UpdateShields()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2346316) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void CheckSpawnBoss()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23458EA) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnEnemyReleased(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x234683B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnEnemyDied(Enemy enemy, DamageContainer dc)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23468B6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnLightIntensityChangeFromDarknessAttack(float i)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2346966) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void DarknessAttackStarted()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23469CB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void DarknessExplosion()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23469EB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static bool IsDarknessAttack()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2346B7E) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public static float GetDarknessIntensityMultiplier()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2346B9B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnEnemyDamage(Enemy enemy, DamageContainer dc)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2346C2B) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void OnDisable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2346C86) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FindNextLavaRise()
	{
	}

	private void UpdateLava()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2345AF9) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public GraveyardBossRoom()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2346D90) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
