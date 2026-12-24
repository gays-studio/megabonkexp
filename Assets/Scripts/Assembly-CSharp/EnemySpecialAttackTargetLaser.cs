using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Cpp2IlInjected;
using UnityEngine;

public class EnemySpecialAttackTargetLaser : EnemySpecialAttackPrefab
{
	public Transform laser;

	public Transform laserEnd;

	private float speed;

	private float defaultMaxSpeed;

	private float maxSpeed;

	public Transform blackhole;

	private float maxLaserLength;

	private float laserLength;

	private float overAtTime;

	private float timeToMaxSpeed;

	private float speedTimer;

	private float damageCooldown;

	private float nextDamageReadyTime;

	protected override void Init()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22CBBE8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private Vector3 GetLaserPosition()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22CC22F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22CC30D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22CC4D4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnTriggerStay(Collider other)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22CCD46) is corrupt (Mismatched instance parameter. Expecting an instance of Assets.Scripts.Game.Combat.EnemySpecialAttacks.EnemySpecialAttack, actually {'this' (function parameter, type EnemySpecialAttackTargetLaser)}) and cannot be created as IL.");
	}

	public EnemySpecialAttackTargetLaser()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22CCE3E) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
