using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Cpp2IlInjected;
using UnityEngine;

public class ServerFeed : MonoBehaviour
{
	public GameObject serverFeedPrefab;

	public Transform content;

	private int numMaxPrefabs;

	private readonly List<ServerFeedPrefab> activePrefabs;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2368281) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23683A1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void SetFeed(string text, float duration, Texture icon = null)
	{
		throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x236850E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void TimeoutPrefab(ServerFeedPrefab prefab)
	{
	}

	private void OnItemAdded(EItem eItem)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23688C7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public ServerFeed()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2368A7F) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
