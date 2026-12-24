using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;

public class ProjectileExploding : ProjectileBasic
{
	public float explosionRadius = 5f;

	private float fxCooldown = 0.06f;

	public GameObject explosionEffect;

	private bool exploded;

	protected override bool TryInit(int projectileIndex)
	{
		currentTarget = null;
		exploded = false;
		Enemy enemy = EnemyTargeting.GetEnemy(base.transform.position, WeaponUtility.GetWeaponRange(weaponBase), projectileIndex, weaponBase.weaponData.useVision, null);
		if (enemy == null)
		{
			return false;
		}
		direction = (enemy.GetCenterPosition() - base.transform.position).normalized;
		if (direction != Vector3.zero)
		{
			base.transform.rotation = Quaternion.LookRotation(direction);
		}
		base.transform.position += base.transform.forward * weaponBase.weaponData.spawnOffset.z;
		return true;
	}

	protected override bool CheckCollision(Collider collider, Vector3 normal)
	{
		int layer = collider.gameObject.layer;
		if (((int)GameManager.Instance.whatIsProjectileRaycast & (1 << layer)) != 0)
		{
			if (exploded)
			{
				return false;
			}
			exploded = true;
			Hitscan(collider);
			ProjectileDone();
			if (!FxUtility.weaponCooldowns.ContainsKey(weaponBase.weaponData.eWeapon))
			{
				FxUtility.weaponCooldowns.Add(weaponBase.weaponData.eWeapon, 0f);
			}
			if (MyTime.time > FxUtility.weaponCooldowns[weaponBase.weaponData.eWeapon])
			{
				FxUtility.weaponCooldowns[weaponBase.weaponData.eWeapon] = MyTime.time + fxCooldown;
				PoolManager.Instance.GetProjectileDoneFx(weaponBase.weaponData.eWeapon, explosionEffect).transform.position = base.transform.position;
			}
			return true;
		}
		return false;
	}

	private void Hitscan(Collider collider)
	{
		float range = explosionRadius * WeaponUtility.GetAttackSizeMultiplier(weaponBase);
		Enemy enemy = null;
		if (collider != null && collider.gameObject.layer == LayerMask.NameToLayer("Enemy") && EnemyManager.Instance.GetEnemy(collider, out Enemy enemy2))
		{
			enemy = enemy2;
		}
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, range, out Collider[] buffer);
		bool useSfx = true;
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			Collider collider2 = buffer[i];
			if (EnemyManager.Instance.GetEnemy(collider2, out Enemy enemy3))
			{
				float num = 1f;
				if (enemy != null && enemy != enemy3)
				{
					num = 0.75f;
				}
				Vector3 normalized = (enemy3.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
				DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, null, enemy3, normalized);
				damageContainer.damage *= num;
				enemy3.DamageFromPlayerWeapon(damageContainer);
				weaponAttack.ProjectileHit(collider2.ClosestPoint(base.transform.position), damageContainer.direction, hitEnemy: true, useSfx);
				useSfx = false;
			}
		}
	}
}
