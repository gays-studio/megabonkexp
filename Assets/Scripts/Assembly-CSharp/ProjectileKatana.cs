using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using UnityEngine;

public class ProjectileKatana : ProjectileBase
{
	public float testMultiplier = 1f;

	protected override bool TryInit(int projectileIndex)
	{
		float range = WeaponUtility.GetAttackSizeMultiplier(weaponBase) * 8f;
		Enemy enemy = EnemyTargeting.GetEnemy(base.transform.position, range, projectileIndex, weaponBase.weaponData.useVision, null);
		if (enemy == null)
		{
			return false;
		}
		Vector3 vector = enemy.meshRadius * 0.5f * UnityEngine.Random.insideUnitSphere;
		base.transform.position = enemy.collider.ClosestPoint(MyPlayer.Instance.transform.position + vector);
		CheckZone(weaponBase, projectileRadius, weaponAttack.prefabHit);
		return true;
	}

	public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = null)
	{
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, projectileRadius, out Collider[] buffer);
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			if (EnemyManager.Instance.GetEnemy(buffer[i], out Enemy enemy) && !enemy.IsDead())
			{
				Vector3 normalized = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
				DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, normalized);
				enemy.DamageFromPlayerWeapon(damageContainer);
			}
		}
	}

	protected override Vector3 GetMovementDirection()
	{
		return base.transform.forward;
	}

	protected override void MyFixedUpdate()
	{
	}

	protected override void MyUpdate()
	{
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
}
