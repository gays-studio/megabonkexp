using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using UnityEngine;

public class ProjectileBluetooth : ProjectileBase
{
	protected Enemy target;

	private GameObject lastTarget;

	protected override bool TryInit(int projectileIndex)
	{
		lastHitEnemy = null;
		base.transform.position += base.transform.forward * weaponBase.weaponData.spawnOffset.z;
		target = EnemyTargeting.GetEnemy(base.transform.position, WeaponUtility.GetWeaponRange(weaponBase), projectileIndex, weaponBase.weaponData.useVision, null);
		if (target == null)
		{
			return false;
		}
		lastTarget = target.gameObject;
		direction = (target.GetCenterPosition() - base.transform.position).normalized;
		base.transform.rotation = Quaternion.LookRotation(direction);
		return true;
	}

	protected override void FindMovementDirection()
	{
		target = EnemyTargeting.GetEnemy(base.transform.position, WeaponUtility.GetWeaponRange(weaponBase), 1, weaponBase.weaponData.useVision, lastTarget);
		if (target != null)
		{
			direction = (target.GetCenterPosition() - base.transform.position).normalized;
			lastTarget = target.gameObject;
		}
		else
		{
			direction = Vector3.zero;
		}
	}

	protected override Vector3 GetMovementDirection()
	{
		if (target == null)
		{
			return direction;
		}
		direction = (target.GetCenterPosition() - base.transform.position).normalized;
		return direction;
	}

	protected override void StepMovement()
	{
		if (target == null || target.IsDead())
		{
			FindMovementDirection();
			if (target == null)
			{
				ProjectileDone();
				return;
			}
		}
		Vector3 vector = target.GetCenterPosition() - base.transform.position;
		Vector3 vector2 = GetMovementDirection() * projectileSpeed;
		float sqrMagnitude = vector2.sqrMagnitude;
		float sqrMagnitude2 = vector.sqrMagnitude;
		if (sqrMagnitude2 <= projectileRadius)
		{
			HitTarget();
		}
		Vector3 vector3 = ((sqrMagnitude2 < sqrMagnitude) ? vector : vector2);
		base.transform.position += vector3;
		if (vector3 != Vector3.zero)
		{
			base.transform.rotation = Quaternion.LookRotation(vector3);
		}
		else
		{
			base.transform.rotation = Quaternion.identity;
		}
	}

	private void HitTarget()
	{
		DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, target, GetMovementDirection().normalized);
		target.DamageFromPlayerWeapon(damageContainer);
		weaponAttack.ProjectileHit(target.collider.ClosestPointOnBounds(base.transform.position), GetMovementDirection(), hitEnemy: true, useSfx: true);
		bounces++;
		if (bounces > maxBounces)
		{
			ProjectileDone();
		}
		if (weaponBase.weaponData.amplificationMode == EAmplificationMode.Bounce && weaponBase.weaponData.canBounce)
		{
			FindMovementDirection();
			if (direction == Vector3.zero)
			{
				ProjectileDone();
			}
		}
	}

	protected override bool HitEnemy(Collider collider, Vector3 normal)
	{
		if (target != null)
		{
			target.IsDead();
		}
		return false;
	}

	protected override bool CheckCollision(Collider collider, Vector3 normal)
	{
		return false;
	}

	protected override void CheckSpawnCollision()
	{
	}

	protected override void HitOther(Collider collider, Vector3 normal)
	{
	}

	protected override void MyUpdate()
	{
	}

	protected override void MyFixedUpdate()
	{
	}
}
