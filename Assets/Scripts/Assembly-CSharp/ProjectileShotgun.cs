using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileShotgun : ProjectileBase
{
	public ParticleSystem psBullets;

	private ParticleSystem.EmissionModule psBulletsEmission;

	public float testMultiplier;

	private float forwardOffset;

	private float upOffset;

	private Vector3 attackDir;

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232F85B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private Vector3 GetShootingPosition()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2330CA8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private Vector3 GetAttackDir()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x232FB1E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetBurstCount()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2330180) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private float GetRange()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2330E05) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public void CheckZone(WeaponBase weaponBase)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233038B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private int GetRawQuantity()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2330DBF) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private float GetRadius()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2330E15) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	protected override Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2330E30) is corrupt (Return value is missing) and cannot be created as IL.");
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

	public ProjectileShotgun()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2330EC0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
