using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Cpp2IlInjected;
using UnityEngine;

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

	private float stackRadius;

	private float stackRadiusMin;

	private float stackRadiusMax;

	private float stackRadiusMaxTime;

	public static int maxXpObjects;

	public static int maxGoldObjects;

	public static PickupManager Instance;

	private Vector3 hoverHeight;

	private EPickup[] powerups;

	private float lastPowerupAtTime;

	public static int maxPowerupsOnMap;

	private int numPowerupsOnMap;

	private static readonly Collider[] overlapResults;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2315265) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23154EE) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void SlowUpdate()
	{
	}

	private void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x231573D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private EPickup GetRandomPowerup()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2315DF4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private float GetPowerupDropChance(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2315CD7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private float GetPowerupTimeMultiplier()
	{
		throw new AnalysisFailedException("Writing IL for DivideRegByGlobalAction is not implemented.");
	}

	public Pickup SpawnPickup(EPickup ePickup, Vector3 pos, int value, bool useRandomOffsetPosition = true, float pickupDelay = 0f)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230DD22) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public void CountAdd()
	{
	}

	public void PowerupCountRemove()
	{
	}

	public bool CanSpawnPowerup()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2315C11) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private Pickup SpawnPooledPickup(EPickup ePickup)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23160E5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void PickupTriggered(Pickup pickup)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23148F5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void PickupAllXp()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23044B6) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool CheckOverlap(EPickup ePickup, Vector3 pos, out Pickup overlappingPickup)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2315F71) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public GameObject GetNewPickup(EPickup pickup, Vector3 pos)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x231640D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void DespawnPickup(Pickup pickup)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23162B6) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public PickupManager()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x2316579) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}

	static PickupManager()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2316607) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
