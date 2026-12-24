using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;

public class Rocket : MonoBehaviour
{
	private float damage;

	private float spawnedAtTime;

	private float projectileSpeed;

	public float projectileRadius;

	private float upTime = 0.5f;

	private float expirationTime;

	private WeaponBase weaponBase;

	private bool useGenericPool;

	private string damageSource;

	public Action A_ProjectileDone;

	private Vector3 startDirection;

	private Vector3 lastDirection;

	private Enemy targetEnemy;

	private Vector3 currentDir;

	private float nextFindTime;

	protected static readonly RaycastHit[] raycastBuffer = new RaycastHit[1];

	private float procCoefficient;

	private DamageContainer reuseDc = new DamageContainer(0f, "");

	public void Set(Vector3 pos, float damage, float procCoefficient, WeaponBase weaponBase, bool useGenericPool, string damageSource)
	{
		this.damageSource = damageSource;
		base.gameObject.SetActive(value: true);
		this.useGenericPool = useGenericPool;
		this.weaponBase = weaponBase;
		this.damage = damage;
		if (weaponBase != null)
		{
			projectileSpeed = WeaponUtility.GetProjectileSpeed(weaponBase) * 0.45f;
		}
		else
		{
			projectileSpeed = PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier) * 0.45f;
		}
		upTime = 0.5f / PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier);
		base.transform.position = pos;
		spawnedAtTime = MyTime.time;
		expirationTime = spawnedAtTime + 3f;
		CheckSpawnCollision();
		lastDirection = Vector3.up;
		this.procCoefficient = procCoefficient;
		startDirection = (Vector3.up + UnityEngine.Random.insideUnitSphere * 0.5f).normalized;
	}

	private void FixedUpdate()
	{
		if (!MyTime.paused)
		{
			StepMovement();
			CheckTimeout();
		}
	}

	private Vector3 GetMovementDirection()
	{
		if (targetEnemy == null || targetEnemy.IsDead())
		{
			FindTarget();
		}
		if (targetEnemy == null)
		{
			return lastDirection;
		}
		float num = 1f - Mathf.Clamp01((MyTime.time - spawnedAtTime) / upTime);
		Vector3 normalized = (targetEnemy.GetCenterPosition() - base.transform.position).normalized;
		currentDir = Vector3.Lerp(currentDir, normalized, Time.fixedDeltaTime * 10f * projectileSpeed);
		if (num > 0f)
		{
			lastDirection = (startDirection * num + currentDir * (1f - num)).normalized;
		}
		else
		{
			lastDirection = currentDir;
		}
		return lastDirection;
	}

	public void SetTarget(Enemy targetEnemy)
	{
		this.targetEnemy = targetEnemy;
	}

	private void FindTarget()
	{
		if (!(MyTime.time < nextFindTime))
		{
			nextFindTime = MyTime.time + 0.5f;
			targetEnemy = EnemyTargeting.GetRandomEnemyInRadius(base.transform.position, 30f, useVision: true, null);
		}
	}

	protected virtual void StepMovement()
	{
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, projectileRadius, out Collider[] buffer);
		bool flag = false;
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			flag = CheckCollision(buffer[0], Vector3.zero);
		}
		Vector3 normalized = GetMovementDirection().normalized;
		if (!flag && Physics.SphereCastNonAlloc(base.transform.position, projectileRadius, normalized, raycastBuffer, projectileSpeed, GameManager.Instance.whatIsProjectileRaycast, QueryTriggerInteraction.Ignore) > 0)
		{
			CheckCollision(raycastBuffer[0].collider, raycastBuffer[0].normal);
		}
		base.transform.rotation = Quaternion.LookRotation(normalized);
		base.transform.position += normalized * projectileSpeed;
	}

	protected virtual void CheckSpawnCollision()
	{
		if (EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, projectileRadius, out Collider[] buffer) > 0)
		{
			CheckCollision(buffer[0], Vector3.zero);
		}
	}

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

	private bool HitEnemy(Collider collider, Vector3 normal)
	{
		if (!base.gameObject.activeSelf)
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
		DamageContainer dc;
		if (weaponBase != null)
		{
			Vector3 normalized = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
			dc = WeaponUtility.GetDamageContainer(weaponBase, null, enemy, normalized);
		}
		else
		{
			reuseDc.Reuse(procCoefficient, damageSource);
			reuseDc.damage = damage;
			reuseDc.enemy = enemy;
			dc = reuseDc;
		}
		enemy.DamageFromPlayerWeapon(dc);
		ProjectileDone();
		return true;
	}

	private void HitOther(Collider collider, Vector3 normal)
	{
		ProjectileDone();
	}

	private void CheckTimeout()
	{
		if (base.gameObject.activeInHierarchy && MyTime.time >= expirationTime)
		{
			ProjectileDone();
		}
	}

	protected void ProjectileDone()
	{
		if (base.gameObject.activeSelf)
		{
			GameObject gameObject = PoolManager.Instance.explosionPool.Get();
			if (gameObject != null)
			{
				gameObject.transform.position = base.transform.position + base.transform.forward;
				gameObject.SetActive(value: true);
			}
			if (useGenericPool)
			{
				base.gameObject.SetActive(value: false);
				PoolManager.Instance.rocketPool.Release(base.gameObject);
			}
			A_ProjectileDone?.Invoke();
		}
	}
}
