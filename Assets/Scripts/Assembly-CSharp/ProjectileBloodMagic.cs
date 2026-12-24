using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using UnityEngine;

public class ProjectileBloodMagic : ProjectileBase
{
	private Enemy target;

	protected override bool TryInit(int projectileIndex)
	{
		Enemy enemy = EnemyTargeting.GetEnemy(base.transform.position, WeaponUtility.GetWeaponRange(weaponBase), projectileIndex, weaponBase.weaponData.useVision, null);
		if (enemy == null)
		{
			return false;
		}
		Vector3 vector = VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere);
		base.transform.position = enemy.GetFeetPosition() + vector * (enemy.meshRadius * 0.4f);
		target = enemy;
		Collider[] buffer;
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, projectileRadius, out buffer);
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy2) && !enemy2.IsDead())
			{
				DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy2, enemy2.GetCenterPosition() - MyPlayer.Instance.transform.position);
				enemy2.DamageFromPlayerWeapon(damageContainer);
				weaponAttack.ProjectileHit(enemy2.collider.ClosestPoint(MyPlayer.Instance.transform.position), GetMovementDirection(), hitEnemy: true, useSfx: true);
			}
		}
		return true;
	}

	protected override void CheckSpawnCollision()
	{
	}

	protected override Vector3 GetMovementDirection()
	{
		return Vector3.zero;
	}

	protected override void MyFixedUpdate()
	{
	}

	protected override void MyUpdate()
	{
		if (!(target == null) && !target.IsDead())
		{
			base.transform.position = target.GetFeetPosition();
		}
	}

	protected override void FindMovementDirection()
	{
	}

	protected override void StepMovement()
	{
	}
}
