using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileWhirlwind : ProjectileBase
{
	public Rigidbody rb;

	private Dictionary<Collider, float> enemyHitCooldowns;

	private float hitCooldown;

	private Vector3 startDirection;

	private float maxSpeed;

	private float speed;

	private float nextCheckDamageTime;

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233242F) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	protected override Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x233275D) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	protected override void MyFixedUpdate()
	{
		CheckRadiusDamage();
	}

	private Vector3 GetRaycastPosition()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23328CA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void StepMovement()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23329B9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void CheckRadiusDamage()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2332821) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Rigidbody, actually {'this' (function parameter, type ProjectileWhirlwind)}) and cannot be created as IL.");
	}

	protected override bool CheckCollision(Collider collider, Vector3 normal)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2333229) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool HitEnemy(Collider collider)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2332F6A) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	protected override void MyUpdate()
	{
	}

	protected override void FindMovementDirection()
	{
	}

	public ProjectileWhirlwind()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23332E5) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
