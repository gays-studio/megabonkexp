using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileMines : ProjectileBase
{
	public Rigidbody rb;

	private float checkInterval;

	private float nextCheckTime;

	private float checkRadius;

	private float scaleInTime;

	private float spawnedAtTime;

	private float scaleMultiplier;

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232BFEC) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232C13D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void MyFixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232C3BB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Explode()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232C58C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Timeout()
	{
	}

	protected override void CheckSpawnCollision()
	{
	}

	protected override Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x232CAE8) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.Il2CppString) and cannot be created as IL.");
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

	public ProjectileMines()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x232CB40) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
