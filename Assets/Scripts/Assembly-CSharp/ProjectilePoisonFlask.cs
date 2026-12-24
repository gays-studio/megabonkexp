using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectilePoisonFlask : ProjectileBase
{
	public Rigidbody rb;

	private float defaultProjectileRadius;

	private float maxProjectileSpeed;

	protected static Collider[] enemyCollidersBuffer;

	public float explosionRadius;

	public EffectPlayer effect;

	private Vector3 explosionSizeDefault;

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232CC98) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private float GetSpeed()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x232D3AA) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	protected override void StepMovement()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232D406) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override bool HitEnemy(Collider collider, Vector3 normal)
	{
		ExplodeFlask();
		return true;
	}

	protected override void HitOther(Collider collider, Vector3 normal)
	{
		ExplodeFlask();
	}

	private float GetExplosionRadius()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232DF80) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private float GetPoisonDuration()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232DFDD) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private int GetNumPoisonStacks()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x232E008) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void ExplodeFlask()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232D965) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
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

	protected override Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x232E0DB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public ProjectilePoisonFlask()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x232E23E) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static ProjectilePoisonFlask()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x232E324) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}
}
