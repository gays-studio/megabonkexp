using System.Collections.Generic;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Scripts.Objects.Pooling
{
	public class PoolManager : MonoBehaviour
	{
		public Transform damageNumbersParent;

		private static int maxCritPrefabs;

		private int maxBonkPrefabs;

		private int maxBulletHitPrefabs;

		private int maxHitNumbers;

		private int maxLightningStrikes;

		private int maxFirefields;

		public const int rocketPoolSize = 200;

		private int orbPoolSize;

		private int explosionPoolSize;

		private static int maxSilver;

		private static int cursedHitsPoolSize;

		private static int charmPoolSize;

		private static int eatPoolSize;

		public static PoolManager Instance;

		private int maxWarningSpheres;

		public GameObject xpPrefab;

		public GameObject goldPrefab;

		public GameObject silverPrefab;

		public GameObject enemyPrefab;

		public GameObject enemySpawnFxPrefab;

		public GameObject damageNumbersPrefab;

		public GameObject pickupEffectPrefab;

		public GameObject goldBurstPrefab;

		public GameObject critEffectPrefab;

		public GameObject lightningStrikePrefab;

		public GameObject footstepPrefab;

		public GameObject enemyStatusSymbolsPrefab;

		public ObjectPool<GameObject> xpPool;

		public ObjectPool<GameObject> goldPool;

		public ObjectPool<GameObject> silverPool;

		public ObjectPool<GameObject> enemyPool;

		public ObjectPool<GameObject> enemySpawnFxPool;

		public ObjectPool<GameObject> damageNumbersPool;

		public ObjectPool<GameObject> pickupeffectPool;

		public ObjectPool<GameObject> goldBurstPool;

		public ObjectPool<GameObject> critEffectPool;

		public ObjectPool<GameObject> lightningStrikePool;

		public ObjectPool<GameObject> footstepPool;

		public ObjectPool<GameObject> enemyStatusSymbolsPool;

		public ObjectPool<GameObject> powerupPool;

		public ObjectPool<GameObject> warningTubePool;

		public ObjectPool<GameObject> warningSpherePool;

		public ObjectPool<GameObject> bullseyePool;

		public ObjectPool<GameObject> poisonPool;

		public GameObject defaultHitPrefab;

		public GameObject powerupPrefab;

		public GameObject warningTube;

		public GameObject warningSphere;

		public GameObject bullseye;

		public GameObject poisonCloud;

		public Dictionary<EWeapon, ObjectPool<GameObject>> weaponAttackPools;

		public Dictionary<EWeapon, ObjectPool<GameObject>> projectilePools;

		public Dictionary<string, ObjectPool<GameObject>> projectileDonePools;

		public Dictionary<string, ObjectPool<GameObject>> projectileHitPools;

		public Dictionary<string, ObjectPool<GameObject>> enemyAttacksPools;

		public Dictionary<EEnemyAttack, ObjectPool<GameObject>> enemyAttacksFxPools;

		private int itemFxPoolSizes;

		public ObjectPool<GameObject> grandmaTonicPool;

		public ObjectPool<GameObject> megaCritPool;

		public ObjectPool<GameObject> executePool;

		public ObjectPool<GameObject> spicyMeatballPool;

		public ObjectPool<GameObject> chainLightningPool;

		public ObjectPool<GameObject> freezeFxPool;

		public ObjectPool<GameObject> firefieldPool;

		public ObjectPool<GameObject> rocketPool;

		public ObjectPool<GameObject> explosionPool;

		public ObjectPool<GameObject> bonkPool;

		public ObjectPool<GameObject> bulletHitPool;

		public ObjectPool<GameObject> cursedHitPool;

		public ObjectPool<GameObject> orbPool;

		public ObjectPool<GameObject> ghostPool;

		public ObjectPool<GameObject> angrySoulPool;

		public ObjectPool<GameObject> charmPool;

		public ObjectPool<GameObject> borgorPool;

		public ObjectPool<GameObject> eatPool;

		public ObjectPool<GameObject> bloodmarkPool;

		public ObjectPool<GameObject> cactusPool;

		public ObjectPool<GameObject> tumbleweedPool;

		public ObjectPool<GameObject> tumbleweedBreakPool;

		public ObjectPool<GameObject> quinMaskPool;

		public ObjectPool<GameObject> snekPool;

		public GameObject grandmaTonicFx;

		public GameObject megaCritFx;

		public GameObject spicyMeatballFx;

		public GameObject chainLightningFx;

		public GameObject freezeFx;

		public GameObject firefield;

		public GameObject rocket;

		public GameObject explosionFx;

		public GameObject bonkFx;

		public GameObject executeFx;

		public GameObject bulletHit;

		public GameObject cursedHit;

		public GameObject orb;

		public GameObject ghost;

		public GameObject angrySoul;

		public GameObject charmFx;

		public GameObject borgor;

		public GameObject eat;

		public GameObject bloodmark;

		public GameObject cactusFx;

		public GameObject tumbleweed;

		public GameObject tumbleweedBreak;

		public GameObject quinMaskFx;

		public GameObject snekFx;

		private Dictionary<GameObject, WeaponAttack> weaponAttacksDict;

		private Dictionary<GameObject, ProjectileBase> projectileDict;

		private Dictionary<GameObject, DamageNumbers> damageNumbersDict;

		private Dictionary<GameObject, AttackHit> attackHitsDict;

		private Dictionary<EWeapon, string> weaponStrings;

		private void Awake()
		{
			if (Instance != null)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
			else
			{
				Instance = this;
			}
		}

		private void Start()
		{
			xpPool = new ObjectPool<GameObject>(() => CreatePooledItem(xpPrefab, xpPool, PickupManager.maxXpObjects), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 20, PickupManager.maxXpObjects);
			goldPool = new ObjectPool<GameObject>(() => CreatePooledItem(goldPrefab, goldPool, MoneyFlying.maxMoneyObjects), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 20, MoneyFlying.maxMoneyObjects);
			silverPool = new ObjectPool<GameObject>(() => CreatePooledItem(silverPrefab, silverPool, MoneyFlying.maxMoneyObjects), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 20, maxSilver);
			enemyPool = new ObjectPool<GameObject>(() => CreatePooledItem(enemyPrefab, enemyPool, EnemyManager.maxNumEnemiesPooled), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, EnemyManager.maxNumEnemiesPooled);
			enemySpawnFxPool = new ObjectPool<GameObject>(() => CreatePooledItem(enemySpawnFxPrefab, enemySpawnFxPool, 20), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, 20);
			damageNumbersPool = new ObjectPool<GameObject>(() => CreatePooledItem(damageNumbersPrefab, damageNumbersPool, maxHitNumbers), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 50, maxHitNumbers);
			pickupeffectPool = new ObjectPool<GameObject>(() => CreatePooledItem(pickupEffectPrefab, pickupeffectPool, 5), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 5, 5);
			goldBurstPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(goldBurstPrefab, goldBurstPool, 10, 1f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, 10);
			critEffectPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(critEffectPrefab, critEffectPool, maxCritPrefabs, 0.5f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, maxCritPrefabs, maxCritPrefabs);
			enemyStatusSymbolsPool = new ObjectPool<GameObject>(() => CreatePooledItem(enemyStatusSymbolsPrefab, enemyStatusSymbolsPool, 100), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, 100);
			powerupPool = new ObjectPool<GameObject>(() => CreatePooledItem(powerupPrefab, powerupPool, PickupManager.maxPowerupsOnMap * 2), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, PickupManager.maxPowerupsOnMap * 2);
			warningTubePool = new ObjectPool<GameObject>(() => CreatePooledItem(warningTube, warningTubePool, maxWarningSpheres), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, maxWarningSpheres);
			warningSpherePool = new ObjectPool<GameObject>(() => CreatePooledItem(warningSphere, warningSpherePool, maxWarningSpheres), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, maxWarningSpheres);
			lightningStrikePool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(lightningStrikePrefab, lightningStrikePool, maxLightningStrikes, 0.4f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, maxLightningStrikes, maxLightningStrikes);
			chainLightningPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(chainLightningFx, chainLightningPool, maxLightningStrikes, 0.18f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, maxLightningStrikes);
			firefieldPool = new ObjectPool<GameObject>(() => CreatePooledItem(firefield, firefieldPool, maxFirefields), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, maxFirefields);
			footstepPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(footstepPrefab, footstepPool, 10, 0.6f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 5, 10);
			bullseyePool = new ObjectPool<GameObject>(() => CreatePooledItem(bullseye, bullseyePool, 20), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 5, 20);
			poisonPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(poisonCloud, poisonPool, 20, 1f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 5, 20);
			grandmaTonicPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(grandmaTonicFx, grandmaTonicPool, itemFxPoolSizes, 0.5f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, itemFxPoolSizes, itemFxPoolSizes);
			megaCritPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(megaCritFx, megaCritPool, itemFxPoolSizes, 0.5f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, itemFxPoolSizes, itemFxPoolSizes);
			executePool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(executeFx, executePool, itemFxPoolSizes, 0.5f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, itemFxPoolSizes, itemFxPoolSizes);
			spicyMeatballPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(spicyMeatballFx, spicyMeatballPool, itemFxPoolSizes, 0.5f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, itemFxPoolSizes, itemFxPoolSizes);
			freezeFxPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(freezeFx, freezeFxPool, itemFxPoolSizes, 1f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, itemFxPoolSizes, itemFxPoolSizes);
			rocketPool = new ObjectPool<GameObject>(() => CreatePooledItem(rocket, rocketPool, 200), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, 200);
			orbPool = new ObjectPool<GameObject>(() => CreatePooledItem(orb, orbPool, orbPoolSize), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, orbPoolSize);
			explosionPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(explosionFx, explosionPool, explosionPoolSize, 1f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, explosionPoolSize);
			bonkPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(bonkFx, bonkPool, maxBonkPrefabs, 1f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, maxBonkPrefabs);
			bulletHitPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(bulletHit, bulletHitPool, maxBulletHitPrefabs, 1.5f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, maxBulletHitPrefabs);
			cursedHitPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(cursedHit, cursedHitPool, cursedHitsPoolSize, 0.5f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, cursedHitsPoolSize);
			ghostPool = new ObjectPool<GameObject>(() => CreatePooledItem(ghost, ghostPool, 180), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, 180);
			angrySoulPool = new ObjectPool<GameObject>(() => CreatePooledItem(angrySoul, angrySoulPool, 100), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, 100);
			charmPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(charmFx, charmPool, charmPoolSize, 0.5f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, charmPoolSize);
			borgorPool = new ObjectPool<GameObject>(() => CreatePooledItem(borgor, borgorPool, ItemBorgor.GetMaxAmount()), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, ItemBorgor.GetMaxAmount());
			eatPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(eat, eatPool, eatPoolSize, 0.7f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, eatPoolSize, eatPoolSize);
			bloodmarkPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(bloodmark, bloodmarkPool, maxBonkPrefabs, 0.7f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, maxBonkPrefabs, maxBonkPrefabs);
			cactusPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(cactusFx, cactusPool, maxBonkPrefabs, 0.35f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, maxBonkPrefabs, maxBonkPrefabs);
			tumbleweedBreakPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(tumbleweedBreak, tumbleweedBreakPool, maxBonkPrefabs, 0.6f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, maxBonkPrefabs, maxBonkPrefabs);
			tumbleweedPool = new ObjectPool<GameObject>(() => CreatePooledItem(tumbleweed, tumbleweedPool, 25), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, 10, 25);
			quinMaskPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(quinMaskFx, quinMaskPool, itemFxPoolSizes, 0.5f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, itemFxPoolSizes, itemFxPoolSizes);
			snekPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(snekFx, snekPool, itemFxPoolSizes, 0.8f), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, itemFxPoolSizes, itemFxPoolSizes);
		}

		public DamageNumbers GetDamageNumber()
		{
			GameObject gameObject = damageNumbersPool.Get();
			if (gameObject == null)
			{
				return null;
			}
			if (gameObject.transform.parent == null)
			{
				gameObject.transform.SetParent(damageNumbersParent);
			}
			if (!damageNumbersDict.ContainsKey(gameObject))
			{
				damageNumbersDict[gameObject] = gameObject.GetComponent<DamageNumbers>();
			}
			return damageNumbersDict[gameObject];
		}

		public WeaponAttack GetAttack(WeaponBase weaponBase)
		{
			EWeapon eWeapon = weaponBase.weaponData.eWeapon;
			if (!weaponAttackPools.ContainsKey(eWeapon))
			{
				int maxAttacksPoolSize = WeaponUtility.GetMaxAttacksPoolSize(eWeapon);
				ObjectPool<GameObject> value = CreateObjectPool(weaponBase.weaponData.attack, maxAttacksPoolSize);
				weaponAttackPools.Add(weaponBase.weaponData.eWeapon, value);
			}
			GameObject gameObject = weaponAttackPools[eWeapon].Get();
			if (gameObject == null)
			{
				return null;
			}
			if (!weaponAttacksDict.ContainsKey(gameObject))
			{
				weaponAttacksDict[gameObject] = gameObject.GetComponent<WeaponAttack>();
			}
			return weaponAttacksDict[gameObject];
		}

		public void ReturnAttack(WeaponAttack weaponAttack)
		{
			weaponAttack.gameObject.SetActive(false);
			weaponAttackPools[weaponAttack.weaponBase.weaponData.eWeapon].Release(weaponAttack.gameObject);
		}

		public ProjectileBase GetProjectile(WeaponAttack weaponAttack)
		{
			EWeapon eWeapon = weaponAttack.weaponBase.weaponData.eWeapon;
			if (!projectilePools.ContainsKey(eWeapon))
			{
				int maxProjectilesPoolSize = WeaponUtility.GetMaxProjectilesPoolSize(eWeapon);
				ObjectPool<GameObject> value = CreateObjectPool(weaponAttack.prefabProjectile, maxProjectilesPoolSize);
				projectilePools.Add(weaponAttack.weaponBase.weaponData.eWeapon, value);
			}
			GameObject gameObject = projectilePools[eWeapon].Get();
			if (gameObject == null)
			{
				return null;
			}
			if (!projectileDict.ContainsKey(gameObject))
			{
				projectileDict[gameObject] = gameObject.GetComponent<ProjectileBase>();
			}
			return projectileDict[gameObject];
		}

		public void ReturnProjectile(WeaponAttack weaponAttack, GameObject projectile)
		{
			projectile.SetActive(false);
			projectilePools[weaponAttack.weaponBase.weaponData.eWeapon].Release(projectile);
		}

		public AttackHit GetProjectileHit(string source, GameObject hitPrefab)
		{
			if (hitPrefab == null)
			{
				hitPrefab = defaultHitPrefab;
			}
			if (!projectileHitPools.ContainsKey(source))
			{
				ObjectPool<GameObject> value = CreateObjectPool(hitPrefab, 20);
				projectileHitPools.Add(source, value);
			}
			GameObject gameObject = projectileHitPools[source].Get();
			if (gameObject == null)
			{
				return null;
			}
			if (!attackHitsDict.ContainsKey(gameObject))
			{
				attackHitsDict[gameObject] = gameObject.GetComponent<AttackHit>();
			}
			return attackHitsDict[gameObject];
		}

		public GameObject GetProjectileDoneFx(EWeapon eWeapon, GameObject hitPrefab)
		{
			if (!weaponStrings.ContainsKey(eWeapon))
			{
				weaponStrings.Add(eWeapon, eWeapon.ToString());
			}
			return GetProjectileDoneFx(weaponStrings[eWeapon], hitPrefab);
		}

		public GameObject GetProjectileDoneFx(string source, GameObject hitPrefab)
		{
			if (hitPrefab == null)
			{
				return null;
			}
			if (!projectileDonePools.ContainsKey(source))
			{
				ObjectPool<GameObject> value = CreateObjectPoolTimeout(hitPrefab, 10, 0.5f);
				projectileDonePools.Add(source, value);
			}
			return projectileDonePools[source].Get();
		}

		private ObjectPool<GameObject> CreateObjectPool(GameObject hitPrefabToUse, int maxObjects)
		{
			ObjectPool<GameObject> newPool = null;
			newPool = new ObjectPool<GameObject>(() => CreatePooledItem(hitPrefabToUse, newPool, maxObjects), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, maxObjects, maxObjects);
			return newPool;
		}

		private ObjectPool<GameObject> CreateObjectPoolTimeout(GameObject hitPrefabToUse, int maxObjects, float timeoutTime)
		{
			ObjectPool<GameObject> newPool = null;
			newPool = new ObjectPool<GameObject>(() => CreatePooledItemTimeout(hitPrefabToUse, newPool, maxObjects, timeoutTime), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, maxObjects, maxObjects);
			return newPool;
		}

		public GameObject GetEnemyAttack(EnemySpecialAttack specialAttack)
		{
			if (string.IsNullOrEmpty(specialAttack.attackName))
			{
				MyLogger.LogError("Enemy special attack name cant be empty...");
			}
			if (!enemyAttacksPools.ContainsKey(specialAttack.attackName))
			{
				int maxObjects = 1024;
				ObjectPool<GameObject> newPool = null;
				newPool = new ObjectPool<GameObject>(() => CreatePooledItem(specialAttack.attackPrefab, newPool, maxObjects), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, maxObjects, maxObjects);
				enemyAttacksPools.Add(specialAttack.attackName, newPool);
			}
			GameObject gameObject = enemyAttacksPools[specialAttack.attackName].Get();
			if (gameObject == null)
			{
				return null;
			}
			gameObject.SetActive(true);
			return gameObject;
		}

		public GameObject GetEnemyAttackFx(EnemySpecialAttackPrefab enemyAttackPrefab)
		{
			EEnemyAttack eAttack = enemyAttackPrefab.eAttack;
			if (!enemyAttacksFxPools.ContainsKey(eAttack))
			{
				int maxObjects = 256;
				ObjectPool<GameObject> newPool = null;
				newPool = new ObjectPool<GameObject>(() => CreatePooledItem(enemyAttackPrefab.attackEffectPrefab, newPool, maxObjects), OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collectionCheck: true, maxObjects, maxObjects);
				enemyAttacksFxPools.Add(eAttack, newPool);
			}
			GameObject gameObject = enemyAttacksFxPools[eAttack].Get();
			if (gameObject == null)
			{
				return null;
			}
			gameObject.SetActive(true);
			return gameObject;
		}

		public void ReturnEnemyAttackFx(EnemyAttackEffectPrefab attackPrefab)
		{
			attackPrefab.gameObject.SetActive(false);
			enemyAttacksFxPools[attackPrefab.eAttack].Release(attackPrefab.gameObject);
		}

		public void ReturnEnemyAttack(EnemySpecialAttackPrefab specialAttackPrefab)
		{
			specialAttackPrefab.gameObject.SetActive(false);
			enemyAttacksPools[specialAttackPrefab.specialAttack.attackName].Release(specialAttackPrefab.gameObject);
		}

		private GameObject CreatePooledItem(GameObject prefab, ObjectPool<GameObject> pool, int maxSize)
		{
			if (pool.CountAll >= maxSize)
			{
				return null;
			}
			return UnityEngine.Object.Instantiate(prefab);
		}

		private GameObject CreatePooledItemTimeout(GameObject prefab, ObjectPool<GameObject> pool, int maxSize, float time)
		{
			if (pool.CountAll >= maxSize)
			{
				return null;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
			ReturnToPool returnToPool = gameObject.GetComponent<ReturnToPool>();
			if (returnToPool == null)
			{
				returnToPool = gameObject.AddComponent<ReturnToPool>();
			}
			returnToPool.SetTime(time, pool);
			return gameObject;
		}

		private void OnReturnedToPool(GameObject obj)
		{
			obj.SetActive(false);
		}

		private void OnTakeFromPool(GameObject obj)
		{
			if (!(obj == null))
			{
				obj.SetActive(true);
			}
		}

		private void OnDestroyPoolObject(GameObject obj)
		{
			UnityEngine.Object.Destroy(obj);
		}

		public PoolManager()
		{
			maxBonkPrefabs = 10;
			maxBulletHitPrefabs = 20;
			maxHitNumbers = 100;
			maxLightningStrikes = 70;
			maxFirefields = 50;
			orbPoolSize = 200;
			explosionPoolSize = 100;
			maxWarningSpheres = 5000;
			weaponAttackPools = new Dictionary<EWeapon, ObjectPool<GameObject>>();
			projectilePools = new Dictionary<EWeapon, ObjectPool<GameObject>>();
			projectileDonePools = new Dictionary<string, ObjectPool<GameObject>>();
			projectileHitPools = new Dictionary<string, ObjectPool<GameObject>>();
			enemyAttacksPools = new Dictionary<string, ObjectPool<GameObject>>();
			enemyAttacksFxPools = new Dictionary<EEnemyAttack, ObjectPool<GameObject>>();
			itemFxPoolSizes = 20;
			weaponAttacksDict = new Dictionary<GameObject, WeaponAttack>();
			projectileDict = new Dictionary<GameObject, ProjectileBase>();
			damageNumbersDict = new Dictionary<GameObject, DamageNumbers>();
			attackHitsDict = new Dictionary<GameObject, AttackHit>();
			weaponStrings = new Dictionary<EWeapon, string>();
		}

		static PoolManager()
		{
			maxCritPrefabs = 20;
			maxSilver = 30;
			cursedHitsPoolSize = 20;
			charmPoolSize = 20;
			eatPoolSize = 10;
		}
	}
}
