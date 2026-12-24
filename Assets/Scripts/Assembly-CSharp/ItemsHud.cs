using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Cpp2IlInjected;
using UnityEngine;

public class ItemsHud : MonoBehaviour
{
	public GameObject prefab;

	private Dictionary<EItem, ItemsHudElementPrefab> itemToPrefab;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x236D8BD) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x236DE89) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnItemAdded(EItem item)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x236DC57) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private void OnItemRemoved(EItem item, bool showEffect)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x236E174) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public ItemsHud()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x236E309) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
