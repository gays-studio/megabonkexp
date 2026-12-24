using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileMelee : ProjectileBase
{
	public class MeleeHit
	{
		public Vector3 pos;

		public Vector3 dir;

		public MeleeHit(Vector3 pos, Vector3 dir)
		{
		}
	}

	public Vector3 colliderOffset;

	public float testMultiplier;

	private float forwardOffset;

	private float upOffset;

	private List<MeleeHit> effectHits;

	private bool useAudio;

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x232B1ED) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232BA53) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void MyFixedUpdate()
	{
	}

	protected override void MyUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232BAAD) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void FindMovementDirection()
	{
	}

	public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = null)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232B4EE) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void SpawnEffect()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x232BD46) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private float GetRadius()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x232BE85) is corrupt (Return value is missing) and cannot be created as IL.");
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

	public ProjectileMelee()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x232BF11) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
