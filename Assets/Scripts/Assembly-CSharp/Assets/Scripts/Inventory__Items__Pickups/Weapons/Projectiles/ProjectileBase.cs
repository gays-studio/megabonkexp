using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{
	public abstract class ProjectileBase : MonoBehaviour
	{
		public WeaponBase weaponBase;

		protected WeaponAttack weaponAttack;

		public float projectileRadius = 0.5f;

		private float baseProjectileRadius;

		public Vector3 direction;

		public int bounces;

		public int maxBounces;

		protected bool timedOut;

		protected float expirationTime;

		protected float projectileSpeed;

		protected static readonly RaycastHit[] raycastBuffer;

		protected Collider lastHitEnemy;

		protected HashSet<Collider> hitEnemies = new HashSet<Collider>();

		public void Set(WeaponBase weaponBase, WeaponAttack weaponAttack, int projectileIndex)
		{
			if (baseProjectileRadius <= 0f)
			{
				baseProjectileRadius = projectileRadius;
			}
			base.gameObject.SetActive(true);
			bounces = 0;
			maxBounces = WeaponUtility.GetProjectileBounces(weaponBase);
			timedOut = false;
			lastHitEnemy = null;
			hitEnemies.Clear();
			this.weaponBase = weaponBase;
			this.weaponAttack = weaponAttack;
			expirationTime = MyTime.time + GetDuration();
			projectileSpeed = WeaponUtility.GetProjectileSpeed(weaponBase);
			projectileRadius = baseProjectileRadius * weaponAttack.GetSize();
			if (TryInit(projectileIndex))
			{
				weaponAttack.SuccessfullySpawnedProjectile(this);
				CheckSpawnCollision();
			}
			else
			{
				ProjectileDone();
			}
		}

		protected float GetDuration()
		{
			return WeaponUtility.GetDuration(weaponBase);
		}

		protected abstract bool TryInit(int projectileIndex);

		private void FixedUpdate()
		{
			if (!MyTime.paused)
			{
				MyFixedUpdate();
				StepMovement();
				CheckTimeout();
			}
		}

		protected virtual void CheckSpawnCollision()
		{
			if (EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, projectileRadius, out Collider[] buffer) > 0)
			{
				CheckCollision(buffer[0], Vector3.zero);
			}
		}

		protected abstract Vector3 GetMovementDirection();

		protected virtual void StepMovement()
		{
			bool flag = false;
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, projectileRadius, out Collider[] buffer);
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				if (CheckCollision(buffer[i], Vector3.zero))
				{
					flag = true;
					break;
				}
			}
			Vector3 normalized = GetMovementDirection().normalized;
			if (!flag && Physics.SphereCastNonAlloc(base.transform.position, projectileRadius, normalized, raycastBuffer, projectileSpeed, GameManager.Instance.whatIsProjectileRaycast, QueryTriggerInteraction.Ignore) > 0)
			{
				CheckCollision(raycastBuffer[0].collider, raycastBuffer[0].normal);
			}
			base.transform.position += normalized * projectileSpeed;
		}

		private void Update()
		{
			if (!MyTime.paused)
			{
				MyUpdate();
			}
		}

		private void CheckTimeout()
		{
			if (base.gameObject.activeInHierarchy && !timedOut && MyTime.time >= expirationTime)
			{
				timedOut = true;
				ProjectileDone();
			}
		}

		protected void ProjectileDone()
		{
			if (base.gameObject.activeInHierarchy)
			{
				base.gameObject.SetActive(false);
				weaponAttack.ProjectileDone(this);
			}
		}

		protected abstract void MyFixedUpdate();

		protected abstract void MyUpdate();

		protected virtual bool CheckCollision(Collider collider, Vector3 normal)
		{
			int layer = collider.gameObject.layer;
			if (layer == LayerMask.NameToLayer("Ground") || layer == LayerMask.NameToLayer("Object"))
			{
				HitOther(collider, normal);
				return true;
			}
			if (collider.gameObject.layer == LayerMask.NameToLayer("Enemy"))
			{
				return HitEnemy(collider, normal);
			}
			return false;
		}

		protected virtual bool HitEnemy(Collider collider, Vector3 normal)
		{
			if (lastHitEnemy == collider)
			{
				return false;
			}
			if (hitEnemies.Contains(collider))
			{
				return false;
			}
			if (!EnemyManager.Instance.GetEnemy(collider, out Enemy enemy))
			{
				return false;
			}
			if (enemy.IsDead())
			{
				return false;
			}
			lastHitEnemy = collider;
			DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, GetMovementDirection().normalized);
			enemy.DamageFromPlayerWeapon(damageContainer);
			if (enemy.IsDead())
			{
				lastHitEnemy = null;
			}
			Vector3 hitPos = collider.ClosestPoint(base.transform.position);
			weaponAttack.ProjectileHit(hitPos, GetMovementDirection(), true, true);
			bounces++;
			if (bounces > maxBounces)
			{
				ProjectileDone();
			}
			if (weaponBase.weaponData.amplificationMode == EAmplificationMode.Pierce)
			{
				hitEnemies.Add(collider);
			}
			else if (weaponBase.weaponData.amplificationMode == EAmplificationMode.Bounce && weaponBase.weaponData.canBounce)
			{
				FindMovementDirection();
				if (direction == Vector3.zero)
				{
					ProjectileDone();
				}
			}
			return true;
		}

		protected abstract void FindMovementDirection();

		protected virtual void HitOther(Collider collider, Vector3 normal)
		{
			Vector3 hitPos = collider.ClosestPointOnBounds(base.transform.position);
			weaponAttack.ProjectileHit(hitPos, GetMovementDirection(), false, true);
			if (!weaponBase.weaponData.canBounce)
			{
				ProjectileDone();
				return;
			}
			bounces++;
			if (bounces > maxBounces)
			{
				ProjectileDone();
				return;
			}
			Vector3 movementDirection = GetMovementDirection();
			base.transform.position -= movementDirection * projectileSpeed;
			if (normal == Vector3.zero && Physics.Raycast(new Ray(base.transform.position, movementDirection.normalized), out RaycastHit hitInfo, 999f, GameManager.Instance.whatIsProjectileRaycast))
			{
				normal = hitInfo.normal;
			}
			if (normal != Vector3.zero)
			{
				direction = Vector3.Reflect(movementDirection, normal);
			}
			else
			{
				base.transform.position += movementDirection * projectileSpeed;
			}
		}

		protected ProjectileBase()
		{
		}

		static ProjectileBase()
		{
			raycastBuffer = new RaycastHit[EnemyManager.maxNumEnemiesPooled + 1];
		}
	}
}
