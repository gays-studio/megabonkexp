using Assets.Scripts.Actors.Enemies;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{
	public class ProjectileHoming : ProjectileBase
	{
		private Enemy enemyTarget;

		protected override bool TryInit(int projectileIndex)
		{
			enemyTarget = null;
			FindMovementDirection();
			return !(enemyTarget == null);
		}

		protected override void FindMovementDirection()
		{
			if (enemyTarget != null)
			{
				_ = enemyTarget.gameObject;
			}
			int projectileIndex = ((bounces > 0) ? 1 : 0);
			Enemy enemy = EnemyTargeting.GetEnemy(base.transform.position, WeaponUtility.GetWeaponRange(weaponBase), projectileIndex, weaponBase.weaponData.useVision, null);
			if (enemy != null)
			{
				enemyTarget = enemy;
				direction = GetMovementDirection();
			}
			else
			{
				DestroySelf();
				direction = Vector3.zero;
			}
		}

		private bool HasBounces()
		{
			return bounces < maxBounces;
		}

		protected override Vector3 GetMovementDirection()
		{
			return (enemyTarget.GetCenterPosition() - base.transform.position).normalized;
		}

		protected override void MyFixedUpdate()
		{
		}

		protected override void MyUpdate()
		{
		}

		private void DestroySelf()
		{
			ProjectileDone();
		}

		public ProjectileHoming()
		{
		}
	}
}
