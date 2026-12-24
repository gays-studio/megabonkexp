using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileFirefield : ProjectileBase
{
	private float spawnTime;

	private float aliveTime;

	private float spawnRadius;

	private Vector3 normal;

	public Firefield firefield;

	private string damageSource;

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2328F45) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	protected override Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23290F8) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.Il2CppString) and cannot be created as IL.");
	}

	protected override void MyFixedUpdate()
	{
	}

	private void CheckDamage()
	{
	}

	protected override void MyUpdate()
	{
	}

	protected override void FindMovementDirection()
	{
	}

	protected override void StepMovement()
	{
	}

	protected override bool CheckCollision(Collider collider, Vector3 normal)
	{
		return 0 != 0;
	}

	public ProjectileFirefield()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23291B7) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type ProjectileFirefield)}) and cannot be created as IL.");
	}
}
