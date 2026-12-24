using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class ProjectileMines : ProjectileBase
{
	public Rigidbody rb;

	private float checkInterval;

	private float nextCheckTime;

	private float checkRadius;

	private float scaleInTime;

	private float spawnedAtTime;

	private float scaleMultiplier;

	protected override bool TryInit(int projectileIndex)
	{
		spawnedAtTime = MyTime.time;
		transform.localScale = Vector3.zero;
		scaleMultiplier = Mathf.Clamp((WeaponUtility.GetAttackSizeMultiplier(weaponBase) - 1f) * 0.3f + 1f, 1f, 3f);
		checkRadius = scaleMultiplier * 2f;
		rb.MovePosition(MyPlayer.Instance.transform.position);
		return true;
	}

	private void Update()
	{
		if (transform.localScale.x < scaleMultiplier)
		{
			float x = Mathf.Clamp01((MyTime.time - spawnedAtTime) / scaleInTime);
			transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one * scaleMultiplier, Easing.OutQuad(x));
		}
	}

	protected override void MyFixedUpdate()
	{
		if (!(spawnedAtTime + scaleInTime > MyTime.time) && !(MyTime.time < nextCheckTime))
		{
			nextCheckTime = MyTime.time + checkInterval;
			Collider[] buffer;
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, transform.position, checkRadius, out buffer);
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy) && !enemy.IsDead())
				{
					Explode();
					break;
				}
			}
		}
	}

	private void Explode()
	{
		Collider[] buffer;
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, transform.position, projectileRadius, out buffer);
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy))
			{
				Vector3 normalized = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
				DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, normalized);
				enemy.DamageFromPlayerWeapon(damageContainer);
				Vector3 hitPos = buffer[i].ClosestPoint(transform.position);
				weaponAttack.ProjectileHit(hitPos, GetMovementDirection(), true, true);
			}
		}
		GameObject gameObject = PoolManager.Instance.explosionPool.Get();
		if (gameObject != null)
		{
			gameObject.transform.position = transform.position;
			gameObject.transform.localScale = Vector3.one * projectileRadius;
		}
		ProjectileDone();
	}

	private void Timeout()
	{
	}

	protected override void CheckSpawnCollision()
	{
	}

	protected override Vector3 GetMovementDirection()
	{
		return Vector3.zero;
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

	public ProjectileMines()
	{
		checkInterval = 0.5f;
		checkRadius = 2f;
		scaleInTime = 0.5f;
	}
}
