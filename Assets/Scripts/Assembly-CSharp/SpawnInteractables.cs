using System.Collections.Generic;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Utility;
using UnityEngine;
using Utility;

public class SpawnInteractables : MonoBehaviour
{
	public GameObject chest;

	public GameObject chestFree;

	private float chestDensity = 0.00012f;

	private float shrineDensity = 4.2E-05f;

	private float chanceForFreeChest = 0.05f;

	public const int numChestsPerStage = 46;

	public const int numShrines = 14;

	private int numRails;

	public GameObject[] rails;

	private Vector3 worldArea;

	private Vector3 worldCenter;

	private float areaMagnitude;

	public void SetArea(Vector3 worldArea, Vector3 worldCenter, float mag)
	{
		this.worldArea = worldArea;
		this.worldCenter = worldCenter;
		areaMagnitude = mag;
	}

	public void SpawnShit()
	{
		SpawnRails();
		SpawnChests();
		SpawnShrines();
		SpawnOther();
	}

	public void SpawnChests()
	{
		if (ChallengesTracker.HasChallengeModifier("no_items"))
		{
			return;
		}
		MyLogger.Log("numChests: " + 46);
		int num = Mathf.RoundToInt(46f * PlayerStats.GetStat(EStat.ChestIncreaseMultiplier));
		if (ChallengesTracker.HasChallengeModifier("turbo"))
		{
			num = 92;
		}
		num = (int)((float)num * MapController.currentMap.numChestsMultiplier);
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < num; i++)
		{
			Vector3 objectSpawnPosition = SpawnPositions.GetObjectSpawnPosition(worldCenter, worldArea, 0.5f, GameManager.Instance.whatIsGroundAndObjects, out var normal);
			if (!(objectSpawnPosition == SpawnPositions.INVALID_POS))
			{
				GameObject original = chest;
				if (MyRandom.random.NextDouble() < (double)chanceForFreeChest)
				{
					original = chestFree;
				}
				GameObject gameObject = UnityEngine.Object.Instantiate(original, objectSpawnPosition, chest.transform.rotation);
				gameObject.transform.rotation = Quaternion.LookRotation(normal);
				list.Add(gameObject);
			}
		}
	}

	public void SpawnShrines()
	{
		MyLogger.Log("numShrines: " + 14);
		List<GameObject> list = new List<GameObject>();
		GameObject[] shrines = MapController.currentMap.shrines;
		foreach (GameObject gameObject in shrines)
		{
			if (MyStats.GetStat(EMyStat.runs.ToString()) > 2f || !gameObject.GetComponentInChildren<InteractableShrineCursed>())
			{
				list.Add(gameObject);
			}
		}
		int num = (int)(14f * MapController.currentMap.numShrinesMultiplier);
		for (int j = 0; j < num; j++)
		{
			Vector3 objectSpawnPosition = SpawnPositions.GetObjectSpawnPosition(worldCenter, worldArea, 0.5f, GameManager.Instance.whatIsGroundAndObjects, out var normal, 50, onlyUseGroundLayer: true, debug: true);
			if (!(objectSpawnPosition == SpawnPositions.INVALID_POS))
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(list[MyRandom.random.Next(0, list.Count)], objectSpawnPosition, chest.transform.rotation);
				gameObject2.transform.rotation = Quaternion.LookRotation(normal);
				gameObject2.transform.Rotate(gameObject2.transform.forward, UnityEngine.Random.Range(0f, 360f), Space.World);
			}
		}
	}

	private void SpawnOther()
	{
		if (!MyAchievements.IsAchievementDone("a_bananarang"))
		{
			Vector3 objectSpawnPosition = SpawnPositions.GetObjectSpawnPosition(worldCenter, worldArea, 0.5f, GameManager.Instance.whatIsGroundAndObjects, out var _, 100, onlyUseGroundLayer: false);
			UnityEngine.Object.Instantiate(EffectManager.Instance.bananaQuest, objectSpawnPosition + Vector3.up * 2f, EffectManager.Instance.bananaQuest.transform.rotation);
		}
	}

	private void SpawnRails()
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < numRails; i++)
		{
			for (int j = 0; j < 5; j++)
			{
				Vector3 objectSpawnPosition = SpawnPositions.GetObjectSpawnPosition(worldCenter, worldArea, 1f, GameManager.Instance.whatIsGroundAndObjects, out var normal);
				if (objectSpawnPosition == SpawnPositions.INVALID_POS)
				{
					continue;
				}
				GameObject gameObject = rails[UnityEngine.Random.Range(0, rails.Length)];
				GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, objectSpawnPosition, gameObject.transform.rotation);
				gameObject2.SetActive(value: true);
				Vector3 normalized = Vector3.Cross(normal, (Vector3.Dot(normal, Vector3.right) > 0.99f) ? Vector3.forward : Vector3.right).normalized;
				Vector3 normalized2 = Vector3.Cross(normalized, normal).normalized;
				gameObject2.transform.rotation = Quaternion.LookRotation(normalized2, normal);
				gameObject2.transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 360f), Space.Self);
				if (!gameObject2.GetComponentInChildren<Rail>().IsValidPosition())
				{
					UnityEngine.Object.Destroy(gameObject2);
					MyLogger.LogError("Cant spawn");
				}
				else if (gameObject2.isStatic)
				{
					list.Add(gameObject2);
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		GameObject gameObject3 = new GameObject(string.Format("RandomObjectsParent{0}", 0));
		foreach (GameObject item in list)
		{
			item.transform.SetParent(gameObject3.transform);
		}
		StaticBatchingUtility.Combine(gameObject3);
	}
}
