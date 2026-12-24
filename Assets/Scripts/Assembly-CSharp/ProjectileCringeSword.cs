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

public class ProjectileCringeSword : ProjectileBase
{
	public GameObject movingProjectile;

	private Vector3 movingProjectileDir;

	private Vector3 hitboxPos;

	private Quaternion movingProjectileRotation;

	private float movingProjectileDuration = 0.3f;

	private float startTime;

	public Vector3 colliderOffset = new Vector3(0f, 0f, 0.5f);

	public float testMultiplier = 1f;

	private float forwardOffset;

	private float upOffset;

	private Vector3 posOffset;

	private float actualProjectileSpeed;

	private new HashSet<Collider> hitEnemies = new HashSet<Collider>();

	private Vector3 movingProjectilePosition;

	protected override bool TryInit(int projectileIndex)
	{
		forwardOffset = weaponBase.weaponData.spawnOffset.z * WeaponUtility.GetAttackSizeMultiplier(weaponBase);
		posOffset = MyPlayer.Instance.playerRenderer.transform.forward * forwardOffset + Vector3.up * weaponBase.weaponData.spawnOffset.y;
		base.transform.position = MyPlayer.Instance.transform.position + posOffset;
		base.transform.rotation = MyPlayer.Instance.playerRenderer.transform.rotation;
		Transform transform = MyPlayer.Instance.playerRenderer.transform;
		Quaternion quaternion = Quaternion.AngleAxis(180f, transform.up) * transform.rotation;
		Vector3 vector = quaternion * Vector3.forward;
		movingProjectile.transform.position = base.transform.position + vector * forwardOffset + Vector3.up * weaponBase.weaponData.spawnOffset.y;
		movingProjectile.transform.rotation = quaternion;
		movingProjectilePosition = movingProjectile.transform.position;
		hitboxPos = movingProjectilePosition;
		movingProjectileDir = vector.normalized;
		movingProjectileRotation = movingProjectile.transform.rotation;
		actualProjectileSpeed = projectileSpeed * (1f + (WeaponUtility.GetAttackSizeMultiplier(weaponBase) - 1f) * 0.5f);
		startTime = MyTime.time;
		hitEnemies.Clear();
		CheckZone(weaponBase, projectileRadius, weaponAttack.prefabHit);
		return true;
	}

	protected override Vector3 GetMovementDirection()
	{
		return base.transform.forward;
	}

	protected override void MyFixedUpdate()
	{
		if (MyTime.time > startTime + movingProjectileDuration)
		{
			return;
		}
		Collider[] buffer;
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, hitboxPos, projectileRadius, out buffer);
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			CheckColliderCustom(buffer[i], 0.5f);
		}
		float num = actualProjectileSpeed * MyTime.fixedDeltaTime;
		int num2 = Physics.SphereCastNonAlloc(hitboxPos, projectileRadius, movingProjectileDir.normalized, ProjectileBase.raycastBuffer, num, GameManager.Instance.whatIsEnemy, QueryTriggerInteraction.Ignore);
		for (int j = 0; j < num2; j++)
		{
			if (!(ProjectileBase.raycastBuffer[j].collider == null))
			{
				CheckColliderCustom(ProjectileBase.raycastBuffer[j].collider, 0.5f);
			}
		}
		hitboxPos += movingProjectileDir * num;
	}

	protected override void MyUpdate()
	{
		base.transform.position = MyPlayer.Instance.transform.position + posOffset;
		movingProjectilePosition += movingProjectileDir * actualProjectileSpeed * MyTime.deltaTime;
		movingProjectile.transform.position = movingProjectilePosition;
		movingProjectile.transform.rotation = movingProjectileRotation;
	}

	public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = null)
	{
		Vector3 vector = base.transform.right * colliderOffset.x + base.transform.up * colliderOffset.y + base.transform.forward * colliderOffset.z;
		float attackSizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(weaponBase);
		Vector3 pos = base.transform.position + vector * attackSizeMultiplier;
		Collider[] buffer;
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, pos, radius, out buffer);
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			CheckColliderCustom(buffer[i], 1f);
		}
	}

	private void CheckColliderCustom(Collider collider, float damageMultiplier)
	{
		if (collider == null || hitEnemies.Contains(collider))
		{
			return;
		}
		if (EnemyManager.Instance.GetEnemy(collider, out var enemy))
		{
			hitEnemies.Add(collider);
			int combinedHp = MyPlayer.Instance.inventory.playerHealth.GetCombinedHp();
			float t = Mathf.Clamp01((float)combinedHp / (float)MyPlayer.Instance.inventory.playerHealth.GetCombinedMaxHp());
			float num = Easing.OutQuad(t);
			float num2 = ((combinedHp == 1) ? 3f : Mathf.Lerp(0.4f, 2.25f, 1f - num));
			Vector3 normalized = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
			DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, normalized);
			damageContainer.damage *= num2 * damageMultiplier;
			enemy.DamageFromPlayerWeapon(damageContainer);
			Vector3 hitPos = collider.ClosestPointOnBounds(base.transform.position);
			weaponAttack.ProjectileHit(hitPos, normalized, hitEnemy: true, useSfx: true);
		}
	}

	private float GetRadius()
	{
		return projectileRadius;
	}

	protected override void StepMovement()
	{
	}

	protected override void CheckSpawnCollision()
	{
	}

	protected override bool CheckCollision(Collider collider, Vector3 normal)
	{
		return false;
	}

	protected override void FindMovementDirection()
	{
	}
}
