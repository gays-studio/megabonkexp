using System.Collections.Generic;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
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
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2249699) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void Start()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22499AC) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public DamageNumbers GetDamageNumber()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x224C2B5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public WeaponAttack GetAttack(WeaponBase weaponBase)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x224C455) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void ReturnAttack(WeaponAttack weaponAttack)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x224C846) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public ProjectileBase GetProjectile(WeaponAttack weaponAttack)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x224C965) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void ReturnProjectile(WeaponAttack weaponAttack, GameObject projectile)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x224CB52) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type Assets.Scripts.Objects.Pooling.PoolManager)}) and cannot be created as IL.");
		}

		public AttackHit GetProjectileHit(string source, GameObject hitPrefab)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x224CC5E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public GameObject GetProjectileDoneFx(EWeapon eWeapon, GameObject hitPrefab)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x224CE3E) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public GameObject GetProjectileDoneFx(string source, GameObject hitPrefab)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x224CF49) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private ObjectPool<GameObject> CreateObjectPool(GameObject hitPrefabToUse, int maxObjects)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x224C69D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private ObjectPool<GameObject> CreateObjectPoolTimeout(GameObject hitPrefabToUse, int maxObjects, float timeoutTime)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x224D0A3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public GameObject GetEnemyAttack(EnemySpecialAttack specialAttack)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x224D306) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public GameObject GetEnemyAttackFx(EnemySpecialAttackPrefab enemyAttackPrefab)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x224D68A) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void ReturnEnemyAttackFx(EnemyAttackEffectPrefab attackPrefab)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x224D906) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void ReturnEnemyAttack(EnemySpecialAttackPrefab specialAttackPrefab)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x224D9B6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private GameObject CreatePooledItem(GameObject prefab, ObjectPool<GameObject> pool, int maxSize)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x224DA78) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private GameObject CreatePooledItemTimeout(GameObject prefab, ObjectPool<GameObject> pool, int maxSize, float time)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x224DB2F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnReturnedToPool(GameObject obj)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x224DBD4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnTakeFromPool(GameObject obj)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x224DC2F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void OnDestroyPoolObject(GameObject obj)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x224DC7E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public PoolManager()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x224DDD1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		static PoolManager()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x224E078) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
