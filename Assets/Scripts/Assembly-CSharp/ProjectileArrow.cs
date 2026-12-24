using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using UnityEngine;

public class ProjectileArrow : ProjectileBase
{
	public TrailRenderer trailRenderer;

	private float upOffset;

	private Vector3 pushDir;

	private float trailStartWidth;

	private static Vector3 baseDir;

	private float speedReduction;

	private float nextCheckDamageTime;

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
		projectileSpeed = ProjectileUtility.GetArrowSpeed(weaponBase);
		speedReduction = ProjectileUtility.GetArrowSpeedReduction(weaponBase);
		if (projectileIndex == 0)
		{
			baseDir = SpawnPositions.INVALID_POS;
			float range = projectileSpeed * projectileSpeed / (2f * speedReduction);
			Enemy enemy = EnemyTargeting.GetEnemy(base.transform.position, range, 0, useVision: true, null);
			if (enemy == null)
			{
				return false;
			}
			baseDir = (enemy.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition()).normalized;
		}
		if (baseDir == SpawnPositions.INVALID_POS)
		{
			return false;
		}
		Vector3 normal = MyPlayer.Instance.playerMovement.GetNormal();
		int attackQuantity = WeaponUtility.GetAttackQuantity(weaponBase);
		float angle = GetAngle(projectileIndex, attackQuantity);
		Vector3 forward = Quaternion.AngleAxis(angle, normal) * baseDir;
		base.transform.rotation = Quaternion.LookRotation(forward, normal);
		base.transform.rotation = Quaternion.LookRotation(forward);
		base.transform.position = MyPlayer.Instance.transform.position;
		return true;
	}

	private float GetAngle(int projectileIndex, int maxIndex)
	{
		if (maxIndex < 2)
		{
			return 0f;
		}
		float num = Mathf.Clamp((float)maxIndex * 2.5f, 0f, 357.5f);
		float t = Mathf.Clamp01((float)projectileIndex / (float)(maxIndex - 1));
		return Mathf.Lerp(0f - num, num, t);
	}

	protected override Vector3 GetMovementDirection()
	{
		return base.transform.forward;
	}

	protected override void MyFixedUpdate()
	{
		if (projectileSpeed > 0f)
		{
			projectileSpeed -= speedReduction;
			projectileSpeed = Mathf.Clamp(projectileSpeed, 0f, 99f);
		}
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

	private void OnDrawGizmosSelected()
	{
		Gizmos.DrawWireSphere(base.transform.position, projectileRadius);
	}

	public ProjectileArrow()
	{
	}
}
