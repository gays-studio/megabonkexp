using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Managers;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
	public class Firefield : MonoBehaviour
	{
		private float collisionCooldown = 0.4f;

		private float spawnTime;

		private float aliveTime;

		private float spawnRadius;

		private Vector3 normal;

		private WeaponBase weaponBase;

		private float damage;

		private string damageSource;

		private DamageContainer recycledDx = new DamageContainer(0f, "");

		private float nextCheckDamageTime;

		private static Dictionary<Collider, int> numTimesEnemiesHitThisTick;

		private static bool hasDamage;

		private static float damageThisTick;

		private float visualRadius;

		private float desiredVisualRadius;

		public void Set(Vector3 pos, Vector3 fallbackPos, float radius, float duration, float damage, WeaponBase weaponBase, string damageSource)
		{
			this.damageSource = damageSource;
			this.weaponBase = weaponBase;
			spawnRadius = radius;
			this.damage = Mathf.Clamp(damage, 1f, float.MaxValue);
			base.transform.position = pos;
			if (Physics.Raycast(new Ray(base.transform.position + Vector3.up, Vector3.down), out RaycastHit hitInfo, 9999f, GameManager.Instance.whatIsGroundAndObjects))
			{
				base.transform.position = hitInfo.point + hitInfo.normal * 0.05f;
				normal = hitInfo.normal.normalized;
				Vector3 normalized = Vector3.ProjectOnPlane(Vector3.forward, hitInfo.normal).normalized;
				base.transform.rotation = Quaternion.LookRotation(normalized, hitInfo.normal);
			}
			else
			{
				base.transform.position = fallbackPos + Vector3.up * 0.05f;
			}
			base.transform.localScale = Vector3.zero;
			spawnTime = MyTime.time;
			aliveTime = duration;
		}

		protected void FixedUpdate()
		{
			if (!IsWeaponAttack() && MyTime.time > spawnTime + aliveTime)
			{
				base.gameObject.SetActive(false);
				PoolManager.Instance.firefieldPool.Release(base.gameObject);
			}
			CheckDamage();
		}

		private bool IsWeaponAttack()
		{
			return weaponBase != null;
		}

		private void LateUpdate()
		{
			TryPopDamage();
			if (damageThisTick > 0f)
			{
				damageThisTick = 0f;
			}
		}

		private void CheckDamage()
		{
			if (MyTime.time < nextCheckDamageTime)
			{
				return;
			}
			nextCheckDamageTime = MyTime.time + collisionCooldown;
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, GetHitboxRadius(), out Collider[] buffer);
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
				if (!EnemyManager.Instance.GetEnemy(item.Key, out Enemy enemy))
				{
					continue;
				}
				Vector3 vector = VectorExtensions.XZVector(enemy.transform.position - MyPlayer.Instance.transform.position);
				if (IsWeaponAttack())
				{
					DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, null, enemy, vector);
					damageContainer.damage *= item.Value;
					enemy.DamageFromPlayerWeapon(damageContainer);
					damageThisTick += damageContainer.damage;
				}
				else
				{
					recycledDx.Reuse(0f, damageSource);
					recycledDx.damage = damage;
					recycledDx.element = EElement.Fire;
					recycledDx.enemy = enemy;
					recycledDx.damage *= item.Value;
					enemy.DamageFromPlayerWeapon(recycledDx);
					damageThisTick += recycledDx.damage;
				}
				EffectManager.Instance.EnemyHitEffect(enemy.GetCenterPosition() + UnityEngine.Random.insideUnitSphere * 0.5f, vector, (bool)enemy, EWeapon.Flamewalker, null, num == 0);
				num++;
			}
			numTimesEnemiesHitThisTick.Clear();
		}

		private float GetEffectiveRadius()
		{
			float num = (MyTime.time - spawnTime) / aliveTime;
			return (1f - num) * spawnRadius;
		}

		private float GetHitboxRadius()
		{
			return GetEffectiveRadius() + 0.5f;
		}

		protected void Update()
		{
			base.transform.localScale = Vector3.Lerp(base.transform.localScale, Vector3.one * GetEffectiveRadius(), Time.deltaTime * 18f);
		}

		private void OnDrawGizmosSelected()
		{
			Gizmos.DrawWireSphere(base.transform.position + Vector3.up * GetEffectiveRadius(), GetEffectiveRadius());
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(base.transform.position + normal, GetEffectiveRadius());
			Gizmos.color = Color.blue;
			Gizmos.DrawWireSphere(base.transform.position + normal, GetHitboxRadius());
		}

		public Firefield()
		{
		}

		static Firefield()
		{
			numTimesEnemiesHitThisTick = new Dictionary<Collider, int>();
		}
	}
}
