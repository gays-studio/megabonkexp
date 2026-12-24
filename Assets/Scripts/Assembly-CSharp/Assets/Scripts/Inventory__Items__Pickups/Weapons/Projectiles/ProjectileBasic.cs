using Assets.Scripts.Actors.Enemies;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{
	public class ProjectileBasic : ProjectileBase
	{
		protected GameObject currentTarget;

		protected override bool TryInit(int projectileIndex)
		{
			currentTarget = null;
			Enemy enemy = EnemyTargeting.GetEnemy(base.transform.position, WeaponUtility.GetWeaponRange(weaponBase), projectileIndex, weaponBase.weaponData.useVision, null);
			if (enemy == null)
			{
				return false;
			}
			direction = (enemy.GetCenterPosition() - base.transform.position).normalized;
			if (direction != Vector3.zero)
			{
				base.transform.rotation = Quaternion.LookRotation(direction);
			}
			base.transform.position += base.transform.forward * weaponBase.weaponData.spawnOffset.z;
			return true;
		}

		protected override void FindMovementDirection()
		{
			Enemy enemy = EnemyTargeting.GetEnemy(base.transform.position, WeaponUtility.GetWeaponRange(weaponBase), 1, weaponBase.weaponData.useVision, null);
			if (enemy == null)
			{
				direction = Vector3.zero;
			}
			else
			{
				direction = (enemy.GetCenterPosition() - base.transform.position).normalized;
			}
		}

		protected override Vector3 GetMovementDirection()
		{
			return direction.normalized;
		}

		protected override void MyFixedUpdate()
		{
		}

		protected override void MyUpdate()
		{
		}

		private void OnCollisionEnter(Collision collision)
		{
			if (collision.contactCount > 0)
			{
				CheckCollision(collision.collider, collision.contacts[0].normal);
			}
			else
			{
				CheckCollision(collision.collider, Vector3.zero);
			}
		}

		private void OnTriggerEnter(Collider collider)
		{
			CheckCollision(collider, Vector3.zero);
		}

		public ProjectileBasic()
		{
		}
	}
}
