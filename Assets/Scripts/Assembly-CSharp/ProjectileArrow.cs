using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileArrow : ProjectileBase
{
	public TrailRenderer trailRenderer;

	private float upOffset;

	private Vector3 pushDir;

	private float trailStartWidth;

	private static Vector3 baseDir;

	private float speedReduction;

	private float nextCheckDamageTime;

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231DD80) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private float GetAngle(int projectileIndex, int maxIndex)
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x231E34C) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
	}

	protected override Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231E3B3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void MyFixedUpdate()
	{
	}

	protected override void MyUpdate()
	{
	}

	protected override void FindMovementDirection()
	{
	}

	private float GetRadius()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x231E425) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	private void OnDrawGizmosSelected()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231E436) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public ProjectileArrow()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x231E47E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
