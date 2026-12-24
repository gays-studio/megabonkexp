using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using UnityEngine;
using Utility;

public class ProjectileShotgun : ProjectileBase
{
	public ParticleSystem psBullets;

	private ParticleSystem.EmissionModule psBulletsEmission;

	public float testMultiplier = 1f;

	private float forwardOffset;

	private float upOffset;

	private Vector3 attackDir;

	protected override bool TryInit(int projectileIndex)
	{
		attackDir = GetAttackDir();
		forwardOffset = weaponBase.weaponData.spawnOffset.z;
		base.transform.position = MyPlayer.Instance.transform.position + attackDir * forwardOffset + Vector3.up * weaponBase.weaponData.spawnOffset.y;
		base.transform.rotation = Quaternion.LookRotation(attackDir);
		SetBurstCount();
		CheckZone(weaponBase);
		return true;
	}

	private Vector3 GetShootingPosition()
	{
		return MyPlayer.Instance.transform.position + Vector3.up * weaponBase.weaponData.spawnOffset.y;
	}

	private Vector3 GetAttackDir()
	{
		Vector3 forward = MyPlayer.Instance.playerRenderer.transform.forward;
		if (MyPlayer.Instance.playerInput.IsAiming())
		{
			Ray ray = UnityEngine.Camera.main.ScreenPointToRay(CrosshairUi.GetCrosshairRaycastPosition());
			if (Physics.SphereCast(ray, 1f, out var hitInfo, 999f, GameManager.Instance.whatIsEnemy))
			{
				if (EnemyManager.Instance.GetEnemy(hitInfo.collider, out var enemy))
				{
					Vector3 point = hitInfo.point;
					point.y = enemy.GetFeetPosition().y;
					return (point - MyPlayer.Instance.GetFeetPosition()).normalized;
				}
				return ray.direction;
			}
			if (Physics.SphereCast(ray, 1f, out var hitInfo2, 999f, GameManager.Instance.whatIsGroundAndObjects))
			{
				return (hitInfo2.point - GetShootingPosition()).normalized;
			}
			return ray.direction;
		}
		Enemy enemy2 = EnemyTargeting.GetEnemy(base.transform.position, WeaponUtility.GetWeaponRange(weaponBase), 0, weaponBase.weaponData.useVision, null);
		if (enemy2 != null)
		{
			return (enemy2.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition()).normalized;
		}
		return forward;
	}

	private void SetBurstCount()
	{
		psBulletsEmission = psBullets.emission;
		int num = Mathf.Clamp(GetRawQuantity() + 3, 1, 20);
		ParticleSystem.Burst burst = psBulletsEmission.GetBurst(0);
		burst.count = num;
		psBulletsEmission.SetBurst(0, burst);
		psBullets.Play();
	}

	private float GetRange()
	{
		return projectileRadius;
	}

	public void CheckZone(WeaponBase weaponBase)
	{
		foreach (Collider item in RaycastUtility.ConeCastNew(base.transform.position, attackDir, GetRange(), 35f))
		{
			if (!EnemyManager.Instance.GetEnemy(item, out var enemy))
			{
				continue;
			}
			float num = Vector3.Distance(item.ClosestPointOnBounds(MyPlayer.Instance.transform.position), MyPlayer.Instance.transform.position);
			float num2 = Mathf.InverseLerp(GetRange(), GetRange() * 0.2f, num);
			if (!(num > GetRange()))
			{
				float num3 = 1f + (float)GetRawQuantity() * 0.25f;
				DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized);
				damageContainer.damage = Mathf.Max(damageContainer.damage * (num2 * num3), 1f);
				enemy.DamageFromPlayerWeapon(damageContainer);
				weaponAttack.ProjectileHit(item.ClosestPoint(base.transform.position), damageContainer.direction, hitEnemy: true, useSfx: true);
			}
		}
	}

	private int GetRawQuantity()
	{
		return (int)(PlayerStats.GetStat(EStat.Projectiles) + weaponBase.GetValue(EStat.Projectiles)) - 1;
	}

	private float GetRadius()
	{
		return projectileRadius;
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
	}

	protected override void FindMovementDirection()
	{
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
