using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileBluetooth : ProjectileBase
{
	protected Enemy target;

	private GameObject lastTarget;

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2323298) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	protected override void FindMovementDirection()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2323635) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2323949) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void StepMovement()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2323B1B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void HitTarget()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2323F3A) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (5)) and cannot be created as IL.");
	}

	protected override bool HitEnemy(Collider collider, Vector3 normal)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2324196) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override bool CheckCollision(Collider collider, Vector3 normal)
	{
		return 0 != 0;
	}

	protected override void CheckSpawnCollision()
	{
	}

	protected override void HitOther(Collider collider, Vector3 normal)
	{
	}

	protected override void MyUpdate()
	{
	}

	protected override void MyFixedUpdate()
	{
	}

	public ProjectileBluetooth()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x232422E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
