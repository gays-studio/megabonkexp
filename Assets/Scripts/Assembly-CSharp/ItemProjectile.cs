using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Pool;

public class ItemProjectile : MonoBehaviour
{
	public bool ignoreGroundCollision;

	public float projectileSpeed = 0.5f;

	public float projectileRadius = 0.5f;

	private float damage;

	protected float spawnedAtTime;

	private float finalProjectileSpeed;

	private float upTime = 0.4f;

	protected float expirationTime;

	private string damageSource;

	protected int projectileIndex;

	protected int projectilesCount;

	private float range;

	private Vector3 startDirection;

	private Vector3 lastDirection;

	private Enemy targetEnemy;

	private Vector3 currentDir;

	private float nextFindTime;

	protected static readonly RaycastHit[] raycastBuffer = new RaycastHit[1];

	private float procCoefficient;

	private DamageContainer reuseDc = new DamageContainer(1f, "");

	public ObjectPool<GameObject> projectilePool;

	public GameObject projectileHitEffect;

	public void Set(Vector3 pos, float damage, float procCoefficient, string damageSource, ObjectPool<GameObject> projectilePool, int projectileIndex, int totalProjectiles, float duration, float range)
	{
		this.damageSource = damageSource;
		base.gameObject.SetActive(value: true);
		this.damage = damage;
		this.projectilePool = projectilePool;
		this.projectileIndex = projectileIndex;
		projectilesCount = totalProjectiles;
		this.range = range;
		finalProjectileSpeed = projectileSpeed * PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier);
		upTime = 0.5f / PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier);
		base.transform.position = pos;
		spawnedAtTime = MyTime.time;
		expirationTime = spawnedAtTime + duration * PlayerStats.GetStat(EStat.DurationMultiplier);
		CheckSpawnCollision();
		this.procCoefficient = procCoefficient;
		startDirection = (Vector3.up + UnityEngine.Random.insideUnitSphere * 0.85f).normalized;
		lastDirection = startDirection;
		Init();
	}

	public void AddDamage(float damage)
	{
		this.damage += damage;
	}

	protected virtual void Init()
	{
	}

	private void FixedUpdate()
	{
		if (!MyTime.paused)
		{
			Step();
			CheckTimeout();
		}
	}

	protected virtual void Step()
	{
		StepAttackMovement();
	}

	protected virtual Vector3 GetMovementDirection()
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
		currentDir = Vector3.Lerp(currentDir, normalized, Time.fixedDeltaTime * 10f * finalProjectileSpeed);
		if (num > 0f)
		{
			lastDirection = (currentDir * (1f - num) + startDirection * num).normalized;
		}
		else
		{
			lastDirection = currentDir;
		}
		return lastDirection;
	}

	private void FindTarget()
	{
		if (!(MyTime.time < nextFindTime))
		{
			nextFindTime = MyTime.time + 0.5f;
			targetEnemy = EnemyTargeting.GetRandomEnemyInRadius(base.transform.position, range * 0.5f, projectileIndex == 0, null);
			if (targetEnemy == null)
			{
				targetEnemy = EnemyTargeting.GetRandomEnemyInRadius(base.transform.position, range * 0.5f, projectileIndex == 0, null);
			}
			if (targetEnemy == null)
			{
				Vector3 vector = MyPlayer.Instance.transform.position + UnityEngine.Random.insideUnitSphere * 8f;
				lastDirection = (vector - base.transform.position).normalized;
			}
		}
	}

	protected virtual void StepAttackMovement()
	{
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, projectileRadius, out var buffer);
		bool flag = false;
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			flag = CheckCollision(buffer[0], Vector3.zero);
		}
		Vector3 normalized = GetMovementDirection().normalized;
		if (!flag && Physics.SphereCastNonAlloc(base.transform.position, projectileRadius, normalized, raycastBuffer, finalProjectileSpeed, GameManager.Instance.whatIsProjectileRaycast, QueryTriggerInteraction.Ignore) > 0)
		{
			CheckCollision(raycastBuffer[0].collider, raycastBuffer[0].normal);
		}
		base.transform.rotation = Quaternion.LookRotation(normalized);
		base.transform.position += normalized * finalProjectileSpeed;
	}

	protected virtual void CheckSpawnCollision()
	{
		if (EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, projectileRadius, out var buffer) > 0)
		{
			CheckCollision(buffer[0], Vector3.zero);
		}
	}

	protected virtual bool CheckCollision(Collider collider, Vector3 normal)
	{
		if (!base.gameObject.activeSelf)
		{
			return false;
		}
		int layer = collider.gameObject.layer;
		if (!ignoreGroundCollision && (layer == LayerMask.NameToLayer("Ground") || layer == LayerMask.NameToLayer("Object")))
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
		if (EnemyManager.Instance.GetEnemy(collider, out var enemy) && !enemy.IsDead())
		{
			reuseDc = WeaponUtility.GetDamageContainer(reuseDc, damage, procCoefficient, damageSource, currentDir, enemy);
			enemy.DamageFromPlayerOther(reuseDc);
			ProjectileDone();
			return true;
		}
		return false;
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

	protected virtual void ProjectileDone()
	{
		EffectManager.Instance.EnemyHitEffect(base.transform.position, GetMovementDirection(), hitEnemy: true, damageSource, null, useSfx: true);
		base.gameObject.SetActive(value: false);
		projectilePool.Release(base.gameObject);
	}
}
