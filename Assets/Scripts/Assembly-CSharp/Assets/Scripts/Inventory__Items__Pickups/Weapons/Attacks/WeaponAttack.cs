using System;
using System.Collections;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks
{
	public class WeaponAttack : MonoBehaviour
	{
		public GameObject prefabProjectile;

		public GameObject prefabMuzzle;

		public GameObject prefabHit;

		public WeaponBase weaponBase;

		protected MyPlayer player;

		private bool attackDone;

		public float projectileSizeMultiplier = 1f;

		public Action A_SpawnedProjectile;

		public static Action<ProjectileBase> A_SpawnedProjectileSuccessfully;

		private float expirationTime;

		private bool isAttacking;

		private int maxNumProjectilesWithoutInterval = 80;

		private float timer;

		private int attackQuantity;

		private int attackQuantityCurrent;

		private float burstInterval;

		private static readonly WaitForEndOfFrame waitEndOfFrame;

		private EnemyScanContainer lastCheckSphere = new EnemyScanContainer(Vector3.zero, -1f, -1f);

		private EnemyScanContainer reuseContainer = new EnemyScanContainer(Vector3.zero, -1f, -1f);

		public bool lastWasSkip;

		private float muzzleCooldown = 0.1f;

		private AttackMuzzle muzzle;

		public void SetAttack(WeaponBase weaponBase, MyPlayer player)
		{
			attackDone = false;
			this.weaponBase = weaponBase;
			this.player = player;
			StartAttackNoCoroutine();
		}

		private void StartAttackNoCoroutine()
		{
			isAttacking = true;
			attackQuantityCurrent = 0;
			attackQuantity = WeaponUtility.GetAttackQuantity(weaponBase);
			burstInterval = WeaponUtility.GetBurstInterval(weaponBase);
			timer = burstInterval;
			if (muzzle != null)
			{
				muzzle.Set(attackQuantity, burstInterval);
			}
		}

		private void FixedUpdate()
		{
			FixedUpdateAttack();
		}

		private void FixedUpdateAttack()
		{
			if (!isAttacking || attackQuantityCurrent >= attackQuantity)
			{
				return;
			}
			timer += MyTime.fixedDeltaTime;
			if (burstInterval <= 0f)
			{
				while (attackQuantityCurrent < attackQuantity && attackQuantityCurrent < maxNumProjectilesWithoutInterval)
				{
					SpawnProjectile(attackQuantityCurrent);
					attackQuantityCurrent++;
				}
				StopAttackNoCoroutine();
				return;
			}
			if (timer >= burstInterval)
			{
				timer = 0f;
				SpawnProjectile(attackQuantityCurrent);
				attackQuantityCurrent++;
			}
			if (attackQuantityCurrent >= attackQuantity)
			{
				StopAttackNoCoroutine();
			}
		}

		private void StopAttackNoCoroutine()
		{
			isAttacking = false;
			attackDone = true;
			expirationTime = MyTime.time + WeaponUtility.GetDuration(weaponBase) + 0.5f;
		}

		private IEnumerator StartAttack()
		{
			float timer = 0f;
			int quantity = WeaponUtility.GetAttackQuantity(weaponBase);
			float burstInterval = WeaponUtility.GetBurstInterval(weaponBase);
			if (muzzle != null)
			{
				muzzle.Set(quantity, burstInterval);
			}
			int num = 0;
			for (int i = 0; i < quantity; i++)
			{
				while (timer < burstInterval)
				{
					if (WeaponUtility.GetBurstInterval(weaponBase) > 0f)
					{
						timer += MyTime.deltaTime;
						yield return waitEndOfFrame;
						num = 0;
					}
				}
				num++;
				SpawnProjectile(i);
				timer = 0f;
				if (num >= maxNumProjectilesWithoutInterval)
				{
					break;
				}
			}
			attackDone = true;
			expirationTime = MyTime.time + WeaponUtility.GetDuration(weaponBase) + 0.5f;
		}

		protected virtual void SpawnProjectile(int projectileIndex)
		{
			float weaponRange = WeaponUtility.GetWeaponRange(weaponBase);
			if (weaponBase.weaponData.onlySpawnWhenCloseEnemies)
			{
				reuseContainer.Set(base.transform.position, MyTime.time, weaponRange);
				if (reuseContainer.IsEqual(lastCheckSphere))
				{
					if (lastWasSkip)
					{
						return;
					}
				}
				else
				{
					lastCheckSphere.Set(reuseContainer.position, reuseContainer.time, reuseContainer.range);
					int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, weaponRange, out Collider[] _);
					lastWasSkip = enemiesInRadiusSafe == 0;
					if (enemiesInRadiusSafe == 0)
					{
						return;
					}
				}
			}
			ProjectileBase projectile = PoolManager.Instance.GetProjectile(this);
			if (!(projectile == null))
			{
				projectile.gameObject.SetActive(true);
				projectile.transform.localScale = prefabProjectile.transform.localScale * GetSize();
				projectile.transform.rotation = GetProjectileRotation();
				projectile.transform.position = GetProjectilePosition();
				projectile.Set(weaponBase, this, projectileIndex);
				A_SpawnedProjectile?.Invoke();
			}
		}

		public float GetSize()
		{
			return WeaponUtility.GetAttackSizeMultiplier(weaponBase) * projectileSizeMultiplier - projectileSizeMultiplier + 1f;
		}

		public void ProjectileDone(ProjectileBase projectile)
		{
			projectile.gameObject.SetActive(false);
			PoolManager.Instance.ReturnProjectile(this, projectile.gameObject);
		}

		public void ProjectileHit(Vector3 hitPos, Vector3 moveDir, bool hitEnemy, bool useSfx)
		{
			if (!(prefabHit == null))
			{
				EffectManager.Instance.EnemyHitEffect(hitPos, moveDir, hitEnemy, weaponBase.weaponData.eWeapon, prefabHit, useSfx);
			}
		}

		public void SuccessfullySpawnedProjectile(ProjectileBase projectile)
		{
			if (prefabMuzzle != null)
			{
				if (!FxUtility.muzzleCooldowns.ContainsKey(weaponBase.weaponData.eWeapon))
				{
					FxUtility.muzzleCooldowns.Add(weaponBase.weaponData.eWeapon, 0f);
				}
				if (MyTime.time >= FxUtility.muzzleCooldowns[weaponBase.weaponData.eWeapon])
				{
					FxUtility.muzzleCooldowns[weaponBase.weaponData.eWeapon] = MyTime.time + muzzleCooldown;
					if (muzzle != null)
					{
						if (!muzzle.gameObject.activeSelf)
						{
							muzzle.gameObject.SetActive(true);
						}
						muzzle.transform.position = projectile.transform.position;
						muzzle.transform.rotation = projectile.transform.rotation;
						muzzle.Play();
					}
					else
					{
						muzzle = UnityEngine.Object.Instantiate(prefabMuzzle, projectile.transform.position, projectile.transform.rotation).GetComponent<AttackMuzzle>();
						muzzle.Set(WeaponUtility.GetAttackQuantity(weaponBase), WeaponUtility.GetBurstInterval(weaponBase));
						muzzle.Play();
					}
				}
			}
			A_SpawnedProjectileSuccessfully?.Invoke(projectile);
		}

		private void Update()
		{
			if (attackDone && MyTime.time >= expirationTime)
			{
				AttackTimeout();
			}
		}

		private void AttackTimeout()
		{
			if (muzzle != null)
			{
				muzzle.gameObject.SetActive(false);
			}
			base.gameObject.SetActive(false);
			PoolManager.Instance.ReturnAttack(this);
		}

		private Vector3 GetProjectilePosition()
		{
			return player.transform.position + Vector3.up * weaponBase.weaponData.spawnOffset.y;
		}

		private Quaternion GetProjectileRotation()
		{
			return player.playerMovement.orientation.rotation;
		}

		public WeaponAttack()
		{
		}

		static WeaponAttack()
		{
			waitEndOfFrame = new WaitForEndOfFrame();
		}
	}
}
