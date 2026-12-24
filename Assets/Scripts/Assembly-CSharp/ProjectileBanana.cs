using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;

public class ProjectileBanana : ProjectileBase
{
	public Transform renderer;

	public TrailRenderer trailRenderer;

	private float trailStartWidth;

	private Vector3 startDirection;

	private Vector3 movementVelocity;

	private Dictionary<Collider, float> enemyHitCooldowns = new Dictionary<Collider, float>();

	private float hitCooldown = 0.24f;

	private float readyToCollectTime;

	private float sqrCollectDistance;

	private float maxSpeed;

	private float returnTime;

	private Vector3 dirToPlayer;

	public Rigidbody rb;

	private float nextCheckDamageTime;

	private static Dictionary<Collider, int> numTimesEnemiesHitThisTick = new Dictionary<Collider, int>();

	private static bool hasDamage;

	private static float damageThisTick;

	private float distToPlayer;

	private bool isCloseToPlayer;

	protected override bool TryInit(int projectileIndex)
	{
		if (trailRenderer != null)
		{
			if (trailStartWidth <= 0f)
			{
				trailStartWidth = trailRenderer.startWidth;
			}
			trailRenderer.Clear();
			trailRenderer.startWidth = trailStartWidth * WeaponUtility.GetAttackSizeMultiplier(weaponBase);
		}
		readyToCollectTime = MyTime.time + 0.5f;
		hitEnemies.Clear();
		enemyHitCooldowns.Clear();
		Enemy enemy = EnemyTargeting.GetEnemy(base.transform.position, WeaponUtility.GetWeaponRange(weaponBase), projectileIndex, weaponBase.weaponData.useVision, null);
		if (enemy == null)
		{
			return false;
		}
		startDirection = (enemy.GetCenterPosition() - base.transform.position).normalized;
		returnTime = 0f;
		maxSpeed = projectileSpeed * 55f;
		movementVelocity = startDirection * maxSpeed;
		rb.MovePosition(base.transform.position);
		sqrCollectDistance = projectileRadius * 0.5f * (projectileRadius * 0.5f);
		return true;
	}

	protected override Vector3 GetMovementDirection()
	{
		return movementVelocity;
	}

	protected override void MyFixedUpdate()
	{
		CheckHitPlayer();
		CheckRadiusDamage();
		dirToPlayer = (MyPlayer.Instance.transform.position - base.transform.position).normalized;
		returnTime = Mathf.Clamp01(returnTime + MyTime.fixedDeltaTime * 0.7f);
		float t = Mathf.Max(0f, returnTime);
		movementVelocity = Vector3.LerpUnclamped(startDirection, dirToPlayer, t) * maxSpeed;
	}

	protected override void StepMovement()
	{
		Collider[] buffer;
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, projectileRadius, out buffer);
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			CheckCollision(buffer[i], Vector3.zero);
		}
		Vector3 normalized = GetMovementDirection().normalized;
		if (IsUsingSphereCast() && Physics.SphereCast(new Ray(base.transform.position, normalized), projectileRadius, out var hitInfo, projectileSpeed * MyTime.fixedDeltaTime, GameManager.Instance.whatIsProjectileRaycast))
		{
			CheckCollision(hitInfo.collider, hitInfo.normal);
		}
		rb.velocity = movementVelocity;
	}

	private bool IsUsingSphereCast()
	{
		int attackQuantity = WeaponUtility.GetAttackQuantity(weaponBase);
		float attackSizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(weaponBase);
		if (attackQuantity >= 7)
		{
			return attackSizeMultiplier < 2.5f;
		}
		return true;
	}

	private void CheckRadiusDamage()
	{
		if (nextCheckDamageTime > MyTime.time)
		{
			return;
		}
		nextCheckDamageTime = MyTime.time + hitCooldown;
		Collider[] buffer;
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, projectileRadius, out buffer);
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			if (!enemyHitCooldowns.TryGetValue(buffer[i], out var value) || !(MyTime.time - value < hitCooldown))
			{
				if (!numTimesEnemiesHitThisTick.ContainsKey(buffer[i]))
				{
					numTimesEnemiesHitThisTick.Add(buffer[i], 0);
				}
				numTimesEnemiesHitThisTick[buffer[i]]++;
				hasDamage = true;
			}
		}
	}

	private void LateUpdate()
	{
		TryPopDamage();
	}

	private void TryPopDamage()
	{
		if (!hasDamage)
		{
			return;
		}
		hasDamage = false;
		int num = 0;
		foreach (KeyValuePair<Collider, int> item in numTimesEnemiesHitThisTick)
		{
			Collider key = item.Key;
			int value = item.Value;
			if (EnemyManager.Instance.GetEnemy(key, out var enemy))
			{
				Vector3 moveDir = VectorExtensions.XZVector(enemy.transform.position - MyPlayer.Instance.transform.position);
				DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, -dirToPlayer);
				damageContainer.damage *= value;
				enemy.DamageFromPlayerWeapon(damageContainer);
				damageThisTick += damageContainer.damage;
				enemyHitCooldowns[key] = MyTime.time;
				if (num < 5)
				{
					EffectManager.Instance.EnemyHitEffect(key.ClosestPoint(base.transform.position), moveDir, (bool)enemy, weaponBase.weaponData.eWeapon, null, num == 0);
				}
				num++;
			}
		}
		numTimesEnemiesHitThisTick.Clear();
	}

	private void CheckHitPlayer()
	{
		if (!(MyTime.time < readyToCollectTime))
		{
			distToPlayer = (MyPlayer.Instance.transform.position - base.transform.position).sqrMagnitude;
			if (distToPlayer < sqrCollectDistance)
			{
				ProjectileDone();
			}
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
		if (EnemyManager.Instance.GetEnemy(collider, out var enemy))
		{
			DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, -dirToPlayer);
			enemy.DamageFromPlayerWeapon(damageContainer);
			damageThisTick += damageContainer.damage;
			weaponAttack.ProjectileHit(collider.ClosestPoint(base.transform.position), GetMovementDirection(), hitEnemy: true, useSfx: true);
			enemyHitCooldowns[collider] = MyTime.time;
			return true;
		}
		return false;
	}

	protected override void MyUpdate()
	{
		renderer.Rotate(Vector3.up, 1200f * Time.deltaTime, Space.Self);
	}

	protected override void FindMovementDirection()
	{
	}
}
