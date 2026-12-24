using System.Collections.Generic;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Managers;
using UnityEngine;

public class RandomObjectPlacer : MonoBehaviour
{
	public Vector3 center;

	public Vector3 size;

	private int numChargeShrines;

	public RandomMapObject[] randomObjects;

	public RandomMapObject chargeShrineSpawns;

	public RandomMapObject greedShrineSpawns;

	private int index;

	public void GenerateInteractables(MapData mapData)
	{
		if (MapController.HasPlayerInventory() && MapController.GetPlayerInventory(null).itemInventory.GetItem(EItem.Beacon) is ItemBeacon itemBeacon)
		{
			chargeShrineSpawns.amount += itemBeacon.GetExtraShrines();
		}
		RandomMapObject[] array = mapData.randomObjectsOverride;
		if (array.Length == 0)
		{
			array = randomObjects;
		}
		RandomObjectSpawner(chargeShrineSpawns, mapData.numShrinesPotsAndOtherMultiplier);
		RandomObjectSpawner(greedShrineSpawns, mapData.numShrinesPotsAndOtherMultiplier);
		RandomMapObject[] array2 = array;
		foreach (RandomMapObject randomObject in array2)
		{
			RandomObjectSpawner(randomObject, mapData.numShrinesPotsAndOtherMultiplier);
		}
	}

	public void Generate(RandomMapObject[] objects, float amountMultiplier)
	{
		for (int i = 0; i < objects.Length; i++)
		{
			RandomObjectSpawner(objects[i], amountMultiplier);
		}
	}

	private void RandomObjectSpawner(RandomMapObject randomObject, float amountMultiplier = 1f)
	{
		if (SaveManager.Instance.config.cfGameSettings.enable_silver_pots == 0)
		{
			if (randomObject.prefabs[0].name == "PotSmallSilver")
			{
				return;
			}
			if (randomObject.prefabs[0].name == "PotBigSilver")
			{
				return;
			}
		}
		int num = 0;
		if (randomObject.prefabs[0].name == "PotSmall" && MapController.HasPlayerInventory() && MapController.GetPlayerInventory(null).itemInventory.GetItem(EItem.Pumpkin) is ItemPumpkin itemPumpkin)
		{
			num += itemPumpkin.GetExtraPotsSmall();
		}
		if (randomObject.prefabs[0].name == "PotBig" && MapController.HasPlayerInventory() && MapController.GetPlayerInventory(null).itemInventory.GetItem(EItem.Pumpkin) is ItemPumpkin itemPumpkin2)
		{
			num += itemPumpkin2.GetExtraPotsBig();
		}
		int num2 = Mathf.RoundToInt((float)randomObject.GetAmount() * amountMultiplier) + num;
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < num2; i++)
		{
			float num3 = UnityEngine.Random.Range(randomObject.scaleMin, randomObject.scaleMax);
			Vector3 normal;
			Vector3 objectSpawnPosition = SpawnPositions.GetObjectSpawnPosition(center + Vector3.up * 999f, size, randomObject.checkRadius * num3, GameManager.Instance.whatIsGroundAndObjects, out normal, 50, true, false, false, randomObject.maxSlopeAngle);
			Vector3 position = objectSpawnPosition + Vector3.up * randomObject.upOffset * num3;
			GameObject gameObject = randomObject.prefabs[UnityEngine.Random.Range(0, randomObject.prefabs.Length)];
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, position, gameObject.transform.rotation);
			if (randomObject.alignWithNormal)
			{
				gameObject2.transform.rotation = Quaternion.LookRotation(normal);
				Vector3 eulers = new Vector3(randomObject.randomRotationVector.x * UnityEngine.Random.Range(0f, 360f), UnityEngine.Random.Range(randomObject.randomRotationVector.y * -180f, randomObject.randomRotationVector.y * 180f), randomObject.randomRotationVector.z * UnityEngine.Random.Range(0f, 360f));
				gameObject2.transform.Rotate(eulers, Space.Self);
			}
			else
			{
				Vector3 eulerAngles = gameObject2.transform.eulerAngles;
				Vector3 euler = new Vector3(eulerAngles.x + UnityEngine.Random.Range(0f, 360f) * randomObject.randomRotationVector.x, eulerAngles.y + UnityEngine.Random.Range(0f, 360f) * randomObject.randomRotationVector.y, eulerAngles.z + UnityEngine.Random.Range(0f, 360f) * randomObject.randomRotationVector.z);
				gameObject2.transform.rotation = Quaternion.Euler(euler);
			}
			gameObject2.transform.localScale *= num3;
			if (gameObject2.isStatic)
			{
				list.Add(gameObject2);
			}
		}
		if (list.Count > 0)
		{
			GameObject gameObject3 = new GameObject($"RandomObjectsParent{index++}");
			foreach (GameObject item in list)
			{
				item.transform.SetParent(gameObject3.transform);
			}
			StaticBatchingUtility.Combine(gameObject3);
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireCube(center, size);
	}

	public RandomObjectPlacer()
	{
		numChargeShrines = 15;
	}
}
