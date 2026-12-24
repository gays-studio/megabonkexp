using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups;
using UnityEngine;
using Utility;

public class InteractableTumbleWeed : BaseInteractable
{
	public const int maxTumbleWeeds = 25;

	private bool broken;

	public Rigidbody rb;

	private Vector3 desiredVelocity;

	private float speed = 5f;

	private float actualSpeed = 5f;

	private Vector3 lastPos;

	public AudioSource audio;

	private float defaultVolume;

	private float startTime;

	private float stopTime;

	private float scaleMultiplier;

	public override bool Interact()
	{
		if (broken)
		{
			return false;
		}
		broken = true;
		if ((float)MyRandom.random.NextDouble() <= 0.75f)
		{
			int value = Mathf.Max(5, Mathf.CeilToInt((float)XpUtility.XpToNextLevelTotal(MyPlayer.Instance.inventory.playerXp.xp) * 0.1f));
			SpawnXp(EPickup.Xp, value, 0.25f);
		}
		else
		{
			MoneyUtility.SpawnSilver(base.transform.position);
		}
		Despawn();
		return true;
	}

	private void Despawn()
	{
		if (Vector3.Distance(MyPlayer.Instance.transform.position, base.transform.position) < 40f)
		{
			GameObject gameObject = PoolManager.Instance.tumbleweedBreakPool.Get();
			if (gameObject != null)
			{
				gameObject.transform.position = base.transform.position;
			}
		}
		base.gameObject.SetActive(value: false);
		PoolManager.Instance.tumbleweedPool.Release(base.gameObject);
	}

	private void OnEnable()
	{
		broken = false;
		Spawn();
	}

	private void SpawnXp(EPickup ePickup, int value, float pickupDelay)
	{
		int num = value;
		for (int i = 0; i < num; i++)
		{
			if (value <= 0)
			{
				break;
			}
			int num2 = 1;
			if (i >= 10)
			{
				num2 = value;
			}
			Pickup pickup = PickupManager.Instance.SpawnPickup(ePickup, base.transform.position + Vector3.up, num2, useRandomOffsetPosition: true, pickupDelay);
			if (pickup != null)
			{
				pickup.StartFollowingPlayer(GameManager.Instance.GetPlayer().transform);
			}
			value -= num2;
		}
	}

	public override string GetInteractString()
	{
		return LocalizationUtility.GetLocalizedString("Game_Interactables", "BREAK_TUMBLEWEED");
	}

	private void Spawn()
	{
		Vector3 position = SpawnPositions.GetRandomSpawnPositionOnMap(999f) + Vector3.up;
		base.transform.position = position;
		rb.MovePosition(position);
		speed = UnityEngine.Random.Range(4f, 10f);
		FindNewDir();
		startTime = MyTime.time;
		stopTime = startTime + UnityEngine.Random.Range(45f, 60f);
	}

	private void FindNewDir()
	{
		desiredVelocity = VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere).normalized * speed;
		actualSpeed = 5f;
	}

	private void FixedUpdate()
	{
		if (MyTime.paused || MyTime.fixedDeltaTime <= 0f)
		{
			return;
		}
		rb.velocity = new Vector3(desiredVelocity.x, rb.velocity.y, desiredVelocity.z);
		float b = Vector3.Distance(VectorExtensions.XZVector(rb.position), lastPos) / MyTime.fixedDeltaTime;
		actualSpeed = Mathf.Lerp(actualSpeed, b, 0.1f);
		if (actualSpeed < 3f)
		{
			FindNewDir();
		}
		lastPos = VectorExtensions.XZVector(rb.position);
		if (MyTime.time > stopTime)
		{
			Despawn();
		}
	}
}
