using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups.Pickups;
using UnityEngine;
using UnityEngine.Pool;
using Utility;

public class PickupManager : MonoBehaviour
{
	public LayerMask whatIsPickups;

	public GameObject hastePrefab;

	public GameObject healthPrefab;

	public GameObject magnetPrefab;

	public GameObject nukePrefab;

	public GameObject ragePrefab;

	public GameObject shieldPrefab;

	public GameObject stonksPrefab;

	public GameObject timeFreezePrefab;

	private PickupStackableList xpList;

	private PickupStackableList goldList;

	private float stackRadius = 0.5f;

	private float stackRadiusMin = 0.5f;

	private float stackRadiusMax = 8f;

	private float stackRadiusMaxTime = 900f;

	public static int maxXpObjects = 300;

	public static int maxGoldObjects = 300;

	public static PickupManager Instance;

	private Vector3 hoverHeight = Vector3.up * 2f;

	private EPickup[] powerups = new EPickup[8]
	{
		EPickup.Haste,
		EPickup.Health,
		EPickup.Magnet,
		EPickup.Nuke,
		EPickup.Rage,
		EPickup.Shield,
		EPickup.Stonks,
		EPickup.Time
	};

	private float lastPowerupAtTime;

	public static int maxPowerupsOnMap = 50;

	private int numPowerupsOnMap;

	private static readonly Collider[] overlapResults = new Collider[301];

	private void Awake()
	{
		if (Instance != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Instance = this;
		xpList = new PickupStackableList(maxXpObjects, EPickup.Xp);
		goldList = new PickupStackableList(maxGoldObjects, EPickup.Gold);
		InvokeRepeating("SlowUpdate", 0f, 10f);
		Enemy.A_EnemyDied = (Action<Enemy, DamageContainer>)Delegate.Combine(Enemy.A_EnemyDied, new Action<Enemy, DamageContainer>(OnEnemyDied));
	}

	private void OnDestroy()
	{
		if (!(Instance != this))
		{
			Enemy.A_EnemyDied = (Action<Enemy, DamageContainer>)Delegate.Remove(Enemy.A_EnemyDied, new Action<Enemy, DamageContainer>(OnEnemyDied));
		}
	}

	private void SlowUpdate()
	{
		float t = Mathf.Clamp01(GameManager.Instance.GetAliveTime() / stackRadiusMaxTime);
		stackRadius = Mathf.Lerp(stackRadiusMin, stackRadiusMax, t);
	}

	private void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
	{
		Vector3 position = enemy.transform.position;
		int num = 1;
		if (MyPlayer.Instance.inventory.itemInventory.items.ContainsKey(EItem.EchoShard))
		{
			num += ((ItemEchoShard)MyPlayer.Instance.inventory.itemInventory.items[EItem.EchoShard]).GetExtraShards();
		}
		for (int i = 0; i < num; i++)
		{
			if (ChallengesTracker.HasChallengeModifier("no_xp"))
			{
				break;
			}
			int value = ((i == 0) ? enemy.GetXp() : 1);
			Pickup pickup = SpawnPickup(EPickup.Xp, position, value);
			if (i > 0 && pickup != null)
			{
				pickup.GetComponent<XpVisuals>().SetEchoXp();
			}
		}
		if (CanSpawnPowerup() && MyRandom.random.NextDouble() < (double)GetPowerupDropChance(enemy))
		{
			EffectManager.Instance.SpawnPickupOrb(GetRandomPowerup(), enemy.GetCenterPosition());
			lastPowerupAtTime = MyTime.time;
		}
		if (GameManager.Instance.GetPlayerInventory().statusEffects.HasStatusEffect(EStatusEffect.Stonks))
		{
			EffectManager.Instance.GoldBurstEffect(enemy.transform.position);
		}
	}

	private EPickup GetRandomPowerup()
	{
		return powerups[MyRandom.random.Next(0, powerups.Length)];
	}

	private float GetPowerupDropChance(Enemy enemy)
	{
		return enemy.GetPowerupDropChance() * PlayerStats.GetStat(EStat.PowerupChance) * GetPowerupTimeMultiplier();
	}

	private float GetPowerupTimeMultiplier()
	{
		return Mathf.Lerp(0f, 2f, Mathf.Clamp01((MyTime.time - lastPowerupAtTime) / 120f));
	}

	public Pickup SpawnPickup(EPickup ePickup, Vector3 pos, int value, bool useRandomOffsetPosition = true, float pickupDelay = 0f)
	{
		Vector3 vector = RaycastUtility.RayToGround(pos) + hoverHeight;
		if (useRandomOffsetPosition)
		{
			Vector3 normalized = UnityEngine.Random.insideUnitSphere.normalized;
			vector += VectorExtensions.XZVector(normalized);
		}
		Pickup pickup = null;
		switch (ePickup)
		{
		case EPickup.Xp:
			if (CheckOverlap(EPickup.Xp, vector, out var overlappingPickup))
			{
				overlappingPickup.AddValue(value);
				return overlappingPickup;
			}
			pickup = xpList.AddPickup(vector);
			break;
		case EPickup.Gold:
			if (CheckOverlap(EPickup.Gold, vector, out var overlappingPickup2))
			{
				overlappingPickup2.AddValue(value);
				return null;
			}
			pickup = goldList.AddPickup(vector);
			break;
		case EPickup.Health:
		case EPickup.Nuke:
		case EPickup.Time:
		case EPickup.Shield:
		case EPickup.Rage:
		case EPickup.Haste:
		case EPickup.Stonks:
		case EPickup.Magnet:
			pickup = SpawnPooledPickup(ePickup);
			break;
		}
		if (pickup != null)
		{
			pickup.Set(vector, value, pickupDelay);
		}
		return pickup;
	}

	public void CountAdd()
	{
		numPowerupsOnMap++;
	}

	public void PowerupCountRemove()
	{
		numPowerupsOnMap--;
	}

	public bool CanSpawnPowerup()
	{
		if (EnemyManager.Instance.IsFinalSwarm())
		{
			return false;
		}
		return numPowerupsOnMap < maxPowerupsOnMap;
	}

	private Pickup SpawnPooledPickup(EPickup ePickup)
	{
		GameObject gameObject = PoolManager.Instance.powerupPool.Get();
		if (gameObject == null)
		{
			throw new Exception("Pickup is null? Need to fix this, shouldn't try to spawn a new powerup if max limit is already reached");
		}
		gameObject.GetComponent<GenericPowerupPrefab>().Set(ePickup);
		return gameObject.GetComponent<Pickup>();
	}

	public void PickupTriggered(Pickup pickup)
	{
		EffectManager.Instance.PickupEffect();
		switch (pickup.ePickup)
		{
		case EPickup.Xp:
			xpList.RemovePickup(pickup);
			break;
		case EPickup.Gold:
			goldList.RemovePickup(pickup);
			break;
		}
		DespawnPickup(pickup);
	}

	public void PickupAllXp()
	{
		foreach (Pickup pickups in xpList.pickupsList)
		{
			pickups.StartFollowingPlayer(GameManager.Instance.GetPlayer().transform);
		}
	}

	private bool CheckOverlap(EPickup ePickup, Vector3 pos, out Pickup overlappingPickup)
	{
		overlappingPickup = null;
		int num = Physics.OverlapSphereNonAlloc(pos, stackRadius, overlapResults, whatIsPickups);
		for (int i = 0; i < num; i++)
		{
			overlappingPickup = overlapResults[i].GetComponent<Pickup>();
			if (!(overlappingPickup == null) && overlappingPickup.ePickup == ePickup)
			{
				return true;
			}
		}
		return false;
	}

	public GameObject GetNewPickup(EPickup pickup, Vector3 pos)
	{
		ObjectPool<GameObject> objectPool = null;
		switch (pickup)
		{
		case EPickup.Xp:
			objectPool = PoolManager.Instance.xpPool;
			break;
		case EPickup.Gold:
			objectPool = PoolManager.Instance.goldPool;
			break;
		}
		GameObject gameObject = objectPool.Get();
		gameObject.transform.position = pos;
		return gameObject;
	}

	public void DespawnPickup(Pickup pickup)
	{
		switch (pickup.ePickup)
		{
		case EPickup.Xp:
			PoolManager.Instance.xpPool.Release(pickup.gameObject);
			break;
		case EPickup.Gold:
			PoolManager.Instance.goldPool.Release(pickup.gameObject);
			break;
		default:
			PoolManager.Instance.powerupPool.Release(pickup.gameObject);
			numPowerupsOnMap--;
			break;
		}
	}
}
