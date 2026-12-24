using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;

public class ProjectileSniper : ProjectileBase
{
	public Vector3 attackDir = Vector3.forward;

	private float bulletSpeed = 800f;

	private float maxDistance;

	private float distTravelled;

	private RaycastHit hitRaycast;

	protected new static readonly RaycastHit[] raycastBuffer = new RaycastHit[EnemyManager.maxNumEnemiesPooled + 1];

	protected override bool TryInit(int projectileIndex)
	{
		attackDir = GetAttackDir(projectileIndex).normalized;
		base.transform.position = GetShootingPosition();
		base.transform.rotation = Quaternion.LookRotation(attackDir);
		base.transform.localScale = Vector3.one * projectileRadius;
		float num = 999f;
		if (Physics.Raycast(base.transform.position, attackDir, out var hitInfo, 999f, GameManager.Instance.whatIsGroundAndObjects))
		{
			num = hitInfo.distance;
			hitRaycast = hitInfo;
		}
		maxDistance = num;
		distTravelled = 0f;
		Hitscan(weaponBase, projectileRadius);
		return true;
	}

	private Vector3 GetShootingPosition()
	{
		return MyPlayer.Instance.transform.position + Vector3.up * weaponBase.weaponData.spawnOffset.y;
	}

	private Vector3 GetAttackDir(int projectileIndex)
	{
		Vector3 forward = MyPlayer.Instance.playerRenderer.transform.forward;
		if (MyPlayer.Instance.playerInput.IsAiming())
		{
			Ray ray = UnityEngine.Camera.main.ScreenPointToRay(CrosshairUi.GetCrosshairRaycastPosition());
			if (Physics.SphereCast(ray, projectileRadius, out var hitInfo, 999f, GameManager.Instance.whatIsEnemy))
			{
				if (EnemyManager.Instance.GetEnemy(hitInfo.collider, out var enemy))
				{
					Vector3 point = hitInfo.point;
					point.y = enemy.GetFeetPosition().y;
					return (point - MyPlayer.Instance.GetFeetPosition()).normalized;
				}
				return ray.direction;
			}
			if (Physics.SphereCast(ray, projectileRadius, out var hitInfo2, 999f, GameManager.Instance.whatIsGroundAndObjects))
			{
				return (hitInfo2.point - GetShootingPosition()).normalized;
			}
			return ray.direction;
		}
		Enemy enemy2 = EnemyTargeting.GetEnemy(base.transform.position, WeaponUtility.GetWeaponRange(weaponBase), projectileIndex, weaponBase.weaponData.useVision, null);
		if (enemy2 != null)
		{
			return (enemy2.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition()).normalized;
		}
		return forward;
	}

	protected override Vector3 GetMovementDirection()
	{
		return attackDir;
	}

	protected override void MyFixedUpdate()
	{
	}

	protected override void MyUpdate()
	{
		if (distTravelled >= maxDistance)
		{
			return;
		}
		float num = bulletSpeed * MyTime.deltaTime;
		base.transform.position += attackDir * num;
		distTravelled += num;
		if (distTravelled >= maxDistance)
		{
			GameObject gameObject = PoolManager.Instance.bulletHitPool.Get();
			if (gameObject != null)
			{
				gameObject.transform.position = hitRaycast.point + hitRaycast.normal * 0.01f;
				gameObject.transform.rotation = Quaternion.LookRotation(hitRaycast.normal);
			}
		}
	}

	protected override void FindMovementDirection()
	{
	}

	public void Hitscan(WeaponBase weaponBase, float radius)
	{
		int num = Physics.SphereCastNonAlloc(base.transform.position, radius, attackDir, raycastBuffer, maxDistance, GameManager.Instance.whatIsEnemy);
		for (int i = 0; i < num; i++)
		{
			if (EnemyManager.Instance.GetEnemy(raycastBuffer[i].collider, out var enemy))
			{
				Vector3 normalized = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
				DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, normalized);
				enemy.DamageFromPlayerWeapon(damageContainer);
				Vector3 hitPos = raycastBuffer[i].collider.ClosestPoint(base.transform.position);
				weaponAttack.ProjectileHit(hitPos, GetMovementDirection(), hitEnemy: true, useSfx: true);
			}
		}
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
