using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts.Game.MapGeneration.MapEvents;
using Assets.Scripts.Managers;
using UnityEngine;

public class MapEventsManager : MonoBehaviour
{
	private MapEvents mapEvents;

	private void Start()
	{
		if (MapController.currentMap.eMap == EMap.Desert)
		{
			mapEvents = new MapEventsDesert();
		}
		mapEvents?.Init();
	}

	private void OnDestroy()
	{
		mapEvents?.Cleanup();
	}

	private void FixedUpdate()
	{
		mapEvents?.Tick();
	}
}
