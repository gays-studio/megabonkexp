using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileBanana : ProjectileBase
{
	public Transform renderer;

	public TrailRenderer trailRenderer;

	private float trailStartWidth;

	private Vector3 startDirection;

	private Vector3 movementVelocity;

	private Dictionary<Collider, float> enemyHitCooldowns;

	private float hitCooldown;

	private float readyToCollectTime;

	private float sqrCollectDistance;

	private float maxSpeed;

	private float returnTime;

	private Vector3 dirToPlayer;

	public Rigidbody rb;

	private float nextCheckDamageTime;

	private static Dictionary<Collider, int> numTimesEnemiesHitThisTick;

	private static bool hasDamage;

	private static float damageThisTick;

	private float distToPlayer;

	private bool isCloseToPlayer;

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231FA21) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x231FE30) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	protected override void MyFixedUpdate()
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x231FEA4) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	protected override void StepMovement()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232064C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private bool IsUsingSphereCast()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2320BA4) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void CheckRadiusDamage()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2320362) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void LateUpdate()
	{
		TryPopDamage();
	}

	private void TryPopDamage()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2320CFC) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void CheckHitPlayer()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2320108) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override bool CheckCollision(Collider collider, Vector3 normal)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2321449) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool HitEnemy(Collider collider)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232153D) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	protected override void MyUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23217CD) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void FindMovementDirection()
	{
	}

	public ProjectileBanana()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2321865) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	static ProjectileBanana()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x232190F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
