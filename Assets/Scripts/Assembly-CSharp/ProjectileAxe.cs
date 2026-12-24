using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class ProjectileAxe : ProjectileBase
{
	public float collisionCooldown = 0.25f;

	public TrailRenderer trailRenderer;

	private float forwardOffset;

	private float upOffset;

	public RandomSfx sfx;

	public GameObject sfxLoop;

	private Vector3 pushDir;

	private static readonly RaycastHit[] _raycastHitBuffer = new RaycastHit[1];

	private Vector3 desiredPosition;

	private Vector3 startPosition;

	private float moveTime = 0.3f;

	private float nextCheckDamageTime;

	private static Dictionary<Collider, int> numTimesEnemiesHitThisTick = new Dictionary<Collider, int>();

	private static bool hasDamage;

	private static float damageThisTick;

	private float moveTimer;

	protected override bool TryInit(int projectileIndex)
	{
		if (trailRenderer != null)
		{
			trailRenderer.Clear();
			trailRenderer.startWidth = WeaponUtility.GetAttackSizeMultiplier(weaponBase) * 0.25f;
		}
		if (projectileIndex == 0)
		{
			sfx.Play();
			sfxLoop.SetActive(true);
		}
		int attackQuantity = WeaponUtility.GetAttackQuantity(weaponBase);
		float angle = GetAngle(projectileIndex, attackQuantity);
		Vector3 forward = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
		base.transform.SetParent(MyPlayer.Instance.playerRenderer.transform);
		base.transform.localRotation = Quaternion.LookRotation(forward);
		base.transform.SetParent(null);
		forwardOffset = 3.4f + projectileRadius * 1.1f;
		base.transform.position = MyPlayer.Instance.transform.position;
		desiredPosition = base.transform.position + base.transform.forward * forwardOffset;
		moveTimer = 0f;
		startPosition = base.transform.position;
		nextCheckDamageTime = 0f;
		if (Physics.RaycastNonAlloc(base.transform.position, base.transform.forward, _raycastHitBuffer, forwardOffset, GameManager.Instance.whatIsGroundAndObjects, QueryTriggerInteraction.Ignore) > 0)
		{
			desiredPosition = _raycastHitBuffer[0].point - base.transform.forward * projectileRadius;
		}
		numTimesEnemiesHitThisTick.Clear();
		return true;
	}

	private float GetAngle(int projectileIndex, int maxIndex)
	{
		if (maxIndex <= 1)
		{
			return 0f;
		}
		int num = Mathf.Clamp(maxIndex * 12, 0, 348);
		return Mathf.Lerp(-num, num, (float)projectileIndex / (float)(maxIndex - 1));
	}

	protected override Vector3 GetMovementDirection()
	{
		return base.transform.forward;
	}

	protected override void MyFixedUpdate()
	{
		CheckDamage();
	}

	private void LateUpdate()
	{
		TryPopDamage();
	}

	private void CheckDamage()
	{
		if (nextCheckDamageTime > MyTime.time)
		{
			return;
		}
		nextCheckDamageTime = MyTime.time + collisionCooldown;
		Vector3 pos = base.transform.position;
		if (moveTimer < 1f)
		{
			pos = Vector3.Lerp(startPosition, desiredPosition, Easing.InOutCirc(moveTimer));
		}
		Collider[] buffer;
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, pos, projectileRadius, out buffer);
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			if (!numTimesEnemiesHitThisTick.ContainsKey(buffer[i]))
			{
				numTimesEnemiesHitThisTick.Add(buffer[i], 0);
			}
			numTimesEnemiesHitThisTick[buffer[i]]++;
			hasDamage = true;
		}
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
				Vector3 vector = VectorExtensions.XZVector(enemy.transform.position - MyPlayer.Instance.transform.position);
				DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, null, enemy, vector);
				damageContainer.damage *= value;
				enemy.DamageFromPlayerWeapon(damageContainer);
				damageThisTick += damageContainer.damage;
				if (num < 5)
				{
					EffectManager.Instance.EnemyHitEffect(key.ClosestPoint(base.transform.position), vector, (bool)enemy, weaponBase.weaponData.eWeapon, null, num == 0);
				}
				num++;
			}
		}
		numTimesEnemiesHitThisTick.Clear();
	}

	protected override void MyUpdate()
	{
		if (moveTimer < 1f)
		{
			moveTimer = Mathf.Min(1f, moveTimer + MyTime.deltaTime / moveTime);
			base.transform.position = Vector3.Lerp(startPosition, desiredPosition, Easing.InOutCirc(moveTimer));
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
