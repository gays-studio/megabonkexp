using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileBloodMagic : ProjectileBase
{
	private Enemy target;

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2322C77) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void CheckSpawnCollision()
	{
	}

	protected override Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2323108) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.Il2CppString) and cannot be created as IL.");
	}

	protected override void MyFixedUpdate()
	{
	}

	protected override void MyUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2323167) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void FindMovementDirection()
	{
	}

	protected override void StepMovement()
	{
	}

	public ProjectileBloodMagic()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23231FE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
