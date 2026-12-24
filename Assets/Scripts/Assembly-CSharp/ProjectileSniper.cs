using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileSniper : ProjectileBase
{
	public Vector3 attackDir;

	private float bulletSpeed;

	private float maxDistance;

	private float distTravelled;

	private RaycastHit hitRaycast;

	protected new static readonly RaycastHit[] raycastBuffer;

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2330F4C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private Vector3 GetShootingPosition()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23319B8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private Vector3 GetAttackDir(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2331341) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2331FDA) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	protected override void MyFixedUpdate()
	{
	}

	protected override void MyUpdate()
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2332084) is corrupt (FieldRead was null) and cannot be created as IL.");
	}

	protected override void FindMovementDirection()
	{
	}

	public void Hitscan(WeaponBase weaponBase, float radius)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2331B42) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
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

	public ProjectileSniper()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23322DB) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static ProjectileSniper()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2332374) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}
}
