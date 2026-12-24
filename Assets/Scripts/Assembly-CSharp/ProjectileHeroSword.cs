using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileHeroSword : ProjectileBase
{
	public GameObject movingProjectile;

	private Vector3 movingProjectileDir;

	private Vector3 hitboxPos;

	private Quaternion movingProjectileRotation;

	private float movingProjectileDuration;

	private float startTime;

	public Vector3 colliderOffset;

	public float testMultiplier;

	private float forwardOffset;

	private float upOffset;

	private Vector3 posOffset;

	private float actualProjectileSpeed;

	private new HashSet<Collider> hitEnemies;

	private Vector3 movingProjectilePosition;

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232926F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2329C83) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void MyFixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2329DB2) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (4)) and cannot be created as IL.");
	}

	protected override void MyUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232A539) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = null)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2329A6C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void CheckColliderCustom(Collider collider, float damageMultiplier)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232A209) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private float GetRadius()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x232A6C5) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	protected override void StepMovement()
	{
	}

	protected override void CheckSpawnCollision()
	{
	}

	protected override bool CheckCollision(Collider collider, Vector3 normal)
	{
		return 0 != 0;
	}

	protected override void FindMovementDirection()
	{
	}

	public ProjectileHeroSword()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x232A74B) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
