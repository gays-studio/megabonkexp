using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileRocket : ProjectileBase
{
	public Rocket rocket;

	private string damageSource;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x232E38B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232E45B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x232E5E8) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.Il2CppString) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x232E62B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnRocketDone()
	{
		ProjectileDone();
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

	protected override void StepMovement()
	{
	}

	public ProjectileRocket()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232E757) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type ProjectileRocket)}) and cannot be created as IL.");
	}
}
