using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileBlackHole : ProjectileBase
{
	public float collisionCooldown;

	private float forwardOffset;

	private float upOffset;

	private Vector3 pushDir;

	private Vector3 defaultSize;

	private float startFadeTime;

	private float maxSize;

	private Vector3 desiredPosition;

	private Vector3 startPosition;

	private float moveTime;

	private float nextCheckDamageTime;

	private HashSet<Enemy> suckedEnemies;

	private float moveTimer;

	private Vector3 startScaleSize;

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2321A68) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2322013) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void MyFixedUpdate()
	{
		CheckDamage();
	}

	private void CheckDamage()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2322143) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDisable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23225D2) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void MyUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23227E5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void FindMovementDirection()
	{
	}

	private float GetRadius()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2322AD5) is corrupt (Return value is missing) and cannot be created as IL.");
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
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2322B16) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public ProjectileBlackHole()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2322B7B) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
