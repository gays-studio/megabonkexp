using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProjectileExploding : ProjectileBasic
{
	public float explosionRadius;

	private float fxCooldown;

	public GameObject explosionEffect;

	private bool exploded;

	protected override bool TryInit(int projectileIndex)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2328205) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	protected override bool CheckCollision(Collider collider, Vector3 normal)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2328635) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Hitscan(Collider collider)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23289D6) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}
}
