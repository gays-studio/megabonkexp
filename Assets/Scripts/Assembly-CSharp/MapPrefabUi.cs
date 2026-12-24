using System;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MapPrefabUi : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
	public RawImage i_map;

	public TextMeshProUGUI t_name;

	private MapData mapData;

	public static Action<MapData> A_SelectMap;

	public void SetMap(MapData mapData)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x23AA94A) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	public void OnSelect(BaseEventData eventData)
	{
	}
}
