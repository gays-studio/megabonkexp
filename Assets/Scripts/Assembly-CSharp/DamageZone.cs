using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;

public class DamageZone : MonoBehaviour
{
	private WeaponBase weaponBase;

	public float cooldown = 0.25f;

	public TrailRenderer trailRenderer;

	public float defaultRadius = 1f;

	private float radius;

	private float nextCheckDamageTime;

	public void Set(WeaponBase weaponBase)
	{
		this.weaponBase = weaponBase;
		UpdateSize();
	}

	private void UpdateSize()
	{
		float attackSizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(weaponBase);
		radius = defaultRadius * attackSizeMultiplier;
		base.transform.localScale = Vector3.one * attackSizeMultiplier;
		if (trailRenderer != null)
		{
			trailRenderer.startWidth = attackSizeMultiplier;
		}
	}

	private void FixedUpdate()
	{
		if (nextCheckDamageTime > MyTime.time)
		{
			return;
		}
		nextCheckDamageTime = MyTime.time + cooldown;
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, radius, out var buffer);
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy))
			{
				Vector3 normalized = (enemy.transform.position - base.transform.position).normalized;
				DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, null, enemy, normalized);
				enemy.DamageFromPlayerWeapon(damageContainer);
				Vector3 hitPos = buffer[i].ClosestPoint(base.transform.position);
				EffectManager.Instance.EnemyHitEffect(hitPos, normalized, (bool)enemy, weaponBase.weaponData.eWeapon, null, i == 0);
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.DrawWireSphere(base.transform.position, defaultRadius);
	}
}
