using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class ProjectileBlackHole : ProjectileBase
{
	public float collisionCooldown = 0.3f;

	private float forwardOffset;

	private float upOffset;

	private Vector3 pushDir;

	private Vector3 defaultSize;

	private float startFadeTime;

	private float maxSize = 35f;

	private Vector3 desiredPosition;

	private Vector3 startPosition;

	private float moveTime = 2f;

	private float nextCheckDamageTime;

	private HashSet<Enemy> suckedEnemies = new HashSet<Enemy>();

	private float moveTimer;

	private Vector3 startScaleSize;

	protected override bool TryInit(int projectileIndex)
	{
		if (defaultSize == Vector3.zero)
		{
			defaultSize = base.transform.localScale;
		}
		if (base.transform.localScale.x > maxSize)
		{
			base.transform.localScale = Vector3.one * maxSize;
		}
		Enemy enemy = EnemyTargeting.GetEnemy(base.transform.position, WeaponUtility.GetWeaponRange(weaponBase), projectileIndex, weaponBase.weaponData.useVision, null);
		if (enemy == null)
		{
			return false;
		}
		Vector3 normalized = (enemy.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition()).normalized;
		forwardOffset = projectileRadius * 1.1f + 8f;
		base.transform.position = MyPlayer.Instance.transform.position;
		desiredPosition = base.transform.position + normalized * forwardOffset;
		moveTimer = 0f;
		startPosition = base.transform.position;
		nextCheckDamageTime = 0f;
		projectileRadius = Mathf.Min(projectileRadius, maxSize * 0.5f);
		startFadeTime = expirationTime - 0.3f;
		startScaleSize = Vector3.zero;
		if (Physics.Raycast(base.transform.position, normalized, out var hitInfo, forwardOffset, GameManager.Instance.whatIsGroundAndObjects))
		{
			desiredPosition = hitInfo.point - base.transform.forward * projectileRadius;
		}
		return true;
	}

	protected override Vector3 GetMovementDirection()
	{
		return base.transform.forward;
	}

	protected override void MyFixedUpdate()
	{
		CheckDamage();
	}

	private void CheckDamage()
	{
		if (nextCheckDamageTime > MyTime.time)
		{
			return;
		}
		nextCheckDamageTime = MyTime.time + collisionCooldown;
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, projectileRadius, out var buffer);
		bool useSfx = true;
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy) && !enemy.IsDead())
			{
				Vector3 direction = VectorExtensions.XZVector(enemy.transform.position - MyPlayer.Instance.transform.position);
				DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, null, enemy, direction);
				damageContainer.knockback = 0f;
				enemy.DamageFromPlayerWeapon(damageContainer);
				if (!enemy.IsStageBoss())
				{
					enemy.enemyMovement.Suck(base.transform);
					suckedEnemies.Add(enemy);
				}
				Vector3 hitPos = buffer[i].ClosestPoint(base.transform.position);
				EffectManager.Instance.EnemyHitEffect(hitPos, direction, (bool)enemy, weaponBase.weaponData.eWeapon, null, useSfx);
				useSfx = false;
			}
		}
	}

	private void OnDisable()
	{
		foreach (Enemy suckedEnemy in suckedEnemies)
		{
			if (suckedEnemy != null)
			{
				suckedEnemy.enemyMovement.StopSuck();
			}
		}
		suckedEnemies.Clear();
	}

	protected override void MyUpdate()
	{
		if (!(moveTimer < 1f))
		{
			return;
		}
		moveTimer = Mathf.Min(1f, moveTimer + MyTime.deltaTime / moveTime);
		base.transform.position = Vector3.Lerp(startPosition, desiredPosition, Easing.OutQuad(moveTimer));
		if (MyTime.time > startFadeTime)
		{
			if (startScaleSize == Vector3.zero)
			{
				startScaleSize = base.transform.localScale;
			}
			float t = Mathf.Clamp01((MyTime.time - startFadeTime) / (expirationTime - startFadeTime));
			base.transform.localScale = Vector3.Lerp(startScaleSize, Vector3.zero, t);
		}
	}

	protected override void FindMovementDirection()
	{
	}

	private float GetRadius()
	{
		return projectileRadius;
	}

	protected override bool CheckCollision(Collider collider, Vector3 normal)
	{
		return false;
	}

	protected override void StepMovement()
	{
	}

	protected override void CheckSpawnCollision()
	{
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.DrawWireSphere(base.transform.position, projectileRadius);
	}
}
