using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;

public class ProjectileWhirlwind : ProjectileBase
{
	public Rigidbody rb;

	private Dictionary<Collider, float> enemyHitCooldowns = new Dictionary<Collider, float>();

	private float hitCooldown = 0.5f;

	private Vector3 startDirection;

	private float maxSpeed;

	private float speed;

	private float nextCheckDamageTime;

	protected override bool TryInit(int projectileIndex)
	{
		hitEnemies.Clear();
		enemyHitCooldowns.Clear();
		base.transform.position = MyPlayer.Instance.GetFeetPosition();
		Enemy enemy = EnemyTargeting.GetEnemy(base.transform.position, WeaponUtility.GetWeaponRange(weaponBase), projectileIndex, weaponBase.weaponData.useVision, null);
		if (enemy == null)
		{
			return false;
		}
		startDirection = (enemy.GetCenterPosition() - base.transform.position).normalized;
		if (startDirection.y > 0f)
		{
			startDirection.y = 0f;
		}
		maxSpeed = projectileSpeed;
		speed = projectileSpeed;
		rb.MovePosition(base.transform.position);
		return true;
	}

	protected override Vector3 GetMovementDirection()
	{
		return startDirection;
	}

	protected override void MyFixedUpdate()
	{
		CheckRadiusDamage();
	}

	private Vector3 GetRaycastPosition()
	{
		return base.transform.position + Vector3.up * projectileRadius;
	}

	protected override void StepMovement()
	{
		Collider[] buffer;
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, GetRaycastPosition(), projectileRadius, out buffer);
		bool flag = false;
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			if (CheckCollision(buffer[i], Vector3.zero))
			{
				flag = true;
				break;
			}
		}
		Vector3 normalized = GetMovementDirection().normalized;
		if (!flag && Physics.SphereCastNonAlloc(GetRaycastPosition(), projectileRadius, normalized, ProjectileBase.raycastBuffer, projectileSpeed * MyTime.fixedDeltaTime, GameManager.Instance.whatIsProjectileRaycast, QueryTriggerInteraction.Ignore) > 0)
		{
			CheckCollision(ProjectileBase.raycastBuffer[0].collider, ProjectileBase.raycastBuffer[0].normal);
		}
		rb.velocity = GetMovementDirection() * speed;
	}

	private void CheckRadiusDamage()
	{
		if (nextCheckDamageTime > MyTime.time)
		{
			return;
		}
		nextCheckDamageTime = MyTime.time + hitCooldown;
		Collider[] buffer;
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, rb.position, projectileRadius, out buffer);
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			HitEnemy(buffer[i]);
		}
	}

	protected override bool CheckCollision(Collider collider, Vector3 normal)
	{
		if (collider.gameObject.layer == LayerMask.NameToLayer("Enemy"))
		{
			return HitEnemy(collider);
		}
		return false;
	}

	private bool HitEnemy(Collider collider)
	{
		if (enemyHitCooldowns.TryGetValue(collider, out var value) && MyTime.time - value < hitCooldown)
		{
			return false;
		}
		if (EnemyManager.Instance.GetEnemy(collider, out var enemy) && !enemy.IsDead())
		{
			Vector3 direction = VectorExtensions.XZVector(enemy.transform.position - MyPlayer.Instance.transform.position);
			DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, direction);
			enemy.DamageFromPlayerWeapon(damageContainer);
			weaponAttack.ProjectileHit(collider.ClosestPoint(base.transform.position), GetMovementDirection(), hitEnemy: true, useSfx: true);
			enemyHitCooldowns[collider] = MyTime.time;
			return true;
		}
		return false;
	}

	protected override void MyUpdate()
	{
	}

	protected override void FindMovementDirection()
	{
	}
}
