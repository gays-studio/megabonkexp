using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

public class FinalFightController : MonoBehaviour
{
	public Transform bossSpawnPoint;

	public Enemy boss;

	public BossPylon[] pylons;

	private List<BossPylon> activePylons;

	public GameObject orbFollowing;

	public GameObject orbShooty;

	public GameObject orbBleed;

	public GameObject stealWeaponWui;

	public AudioSource audioPylonsSpawn;

	public static Action<bool> A_BossDefeated;

	public static Action<float> A_BossDefeatedTime;

	public static bool isFightingFinalBoss;

	private int numWeaponsToTake;

	private int numWeaponsTaken;

	private float takeWeaponAtTime;

	private float weaponTakeInterval;

	private float healInterval;

	private float nextHealTime;

	private float bossDeadGracePeriod;

	private float nextOrbsFollowingTime;

	private float nextOrbsShootyTime;

	private float nextOrbsBleedTime;

	private float lastSpecialAttackTime;

	private float goonsDeadAtTime;

	private float goonSpawnInterval;

	private List<Enemy> goons;

	public static Action A_PylonsStarted;

	public bool isBossDefeated
	{
		get
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D1FB4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}
	}

	public int currentPhase
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22D3D36) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22D2083) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22D2453) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void SpawnBoss()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D1CAE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D27A6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void TakeWeapons()
	{
		throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x22D2E09) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnEnemyReleasedFromPool(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D32F5) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private void OnPlayerDied()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D3B4C) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void StartPhase(int phase)
	{
		StartPylons();
	}

	public void TakeWeapon()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D2EAD) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void GiveWeaponBack()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D42A5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SpecialAttacks()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D2AB5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SpawnOrbsFollowing()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22D4533) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void SpawnOrbsShooty()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22D48B3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void SpawnOrbsBleed()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22D4BF3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private int GetNumOrbs()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22D5264) is corrupt (Return value has a type of FinalFightController, expecting an object of type System.Int32) and cannot be created as IL.");
	}

	private void IgnoreCollisions(List<GameObject> orbs)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D52CD) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SpawnGoons()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22D4F71) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private bool ArePylonsActive()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D5433) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnPylonCharged(BossPylon pylon)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D54B8) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private void PylonsDone()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D5508) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void StartPylons()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D3E51) is corrupt (Mismatched instance parameter. Expecting an instance of Assets.Scripts.Actors.Enemies.Enemy, actually {'this' (function parameter, type FinalFightController)}) and cannot be created as IL.");
	}

	private void PylonHealing()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D2876) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnEnemyDamage(Enemy enemy, DamageContainer dc)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D556F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public FinalFightController()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22D56A1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
