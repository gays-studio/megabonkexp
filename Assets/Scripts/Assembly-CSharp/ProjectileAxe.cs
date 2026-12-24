using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileAxe : ProjectileBase
{
	public float collisionCooldown;

	public TrailRenderer trailRenderer;

	private float forwardOffset;

	private float upOffset;

	public RandomSfx sfx;

	public GameObject sfxLoop;

	private Vector3 pushDir;

	private static readonly RaycastHit[] _raycastHitBuffer;

	private Vector3 desiredPosition;

	private Vector3 startPosition;

	private float moveTime;

	private float nextCheckDamageTime;

	private static Dictionary<Collider, int> numTimesEnemiesHitThisTick;

	private static bool hasDamage;

	private static float damageThisTick;

	private float moveTimer;

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231E56A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private float GetAngle(int projectileIndex, int maxIndex)
	{
		throw new AnalysisFailedException("Writing IL for ConditionalMoveAction is not implemented.");
	}

	protected override Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231EB53) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void MyFixedUpdate()
	{
		CheckDamage();
	}

	private void LateUpdate()
	{
		TryPopDamage();
	}

	private void CheckDamage()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231EC68) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void TryPopDamage()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x231F005) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void MyUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231F713) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void FindMovementDirection()
	{
	}

	private float GetRadius()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x231F7F5) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	protected override bool CheckCollision(Collider collider, Vector3 normal)
	{
		return 0 != 0;
	}

	protected override void StepMovement()
	{
	}

	protected override void CheckSpawnCollision()
	{
	}

	private void OnDrawGizmosSelected()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231F836) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public ProjectileAxe()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x231F880) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static ProjectileAxe()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x231F913) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}
}
