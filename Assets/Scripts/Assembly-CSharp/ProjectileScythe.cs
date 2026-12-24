using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileScythe : ProjectileBase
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

	private float upOffset;

	private float bigHitMultiplierSize;

	private float bigHitMultiplierDamage;

	private bool isThisHitBig;

	public ParticleSystem ps;

	private ParticleSystem.MainModule main;

	public Color defaultColor;

	public Color bigHitColor;

	public static bool nextHitIsBig;

	private static float nextBigHitReadyTime;

	private float bigHitCooldown;

	private List<MeleeHit> effectHits;

	private bool useAudio;

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232E806) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.ParticleSystem, actually {'this' (function parameter, type ProjectileScythe)}) and cannot be created as IL.");
	}

	protected override Vector3 GetMovementDirection()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232F313) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void MyFixedUpdate()
	{
	}

	protected override void MyUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232F36D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void FindMovementDirection()
	{
	}

	public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = null)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x232ECAA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void SpawnEffect()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x232F5E6) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private float GetRadius()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x232F725) is corrupt (Return value is missing) and cannot be created as IL.");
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

	public ProjectileScythe()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x232F7B5) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
