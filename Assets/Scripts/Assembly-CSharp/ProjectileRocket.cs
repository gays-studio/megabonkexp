using System;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using UnityEngine;

public class ProjectileRocket : ProjectileBase
{
	public Rocket rocket;

	private string damageSource;

	private void Awake()
	{
		rocket.A_ProjectileDone = (Action)Delegate.Combine(rocket.A_ProjectileDone, new Action(OnRocketDone));
	}

	protected override bool TryInit(int projectileIndex)
	{
		Enemy enemy = EnemyTargeting.GetEnemy(base.transform.position, WeaponUtility.GetWeaponRange(weaponBase), projectileIndex, weaponBase.weaponData.useVision, null);
		if (enemy == null)
		{
			return false;
		}
		rocket.Set(base.transform.position, 0f, 0f, weaponBase, false, damageSource);
		rocket.SetTarget(enemy);
		return true;
	}

	protected override Vector3 GetMovementDirection()
	{
		return Vector3.zero;
	}

	private void OnDestroy()
	{
		rocket.A_ProjectileDone = (Action)Delegate.Remove(rocket.A_ProjectileDone, new Action(OnRocketDone));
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
		damageSource = EWeapon.Rockets.ToString();
	}
}
