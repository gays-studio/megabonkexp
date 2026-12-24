using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class MapSelectionWindow : MonoBehaviour
{
	public GameObject mapEntryPrefab;

	public SelectionGroupToggleSingle selectionGroup;

	public void InitButtons()
	{
		int num = 0;
		foreach (MapData item in DataManager.Instance.maps.OrderBy((MapData a) => a.unlockOrder).ToList())
		{
			GameObject gameObject = mapEntryPrefab;
			if (num > 0)
			{
				gameObject = UnityEngine.Object.Instantiate(mapEntryPrefab, mapEntryPrefab.transform.parent);
			}
			gameObject.GetComponent<MapEntry>().Set(item);
			num++;
		}
		for (int i = 0; i < mapEntryPrefab.transform.parent.childCount; i++)
		{
			Button component = mapEntryPrefab.transform.parent.GetChild(i).GetComponent<Button>();
			Navigation navigation = component.navigation;
			if (i != 0)
			{
				navigation.selectOnUp = mapEntryPrefab.transform.parent.GetChild(i - 1).GetComponent<Button>();
			}
			if (i != mapEntryPrefab.transform.parent.childCount - 1)
			{
				navigation.selectOnDown = mapEntryPrefab.transform.parent.GetChild(i + 1).GetComponent<Button>();
			}
			component.navigation = navigation;
			selectionGroup.FindButtons();
		}
	}
}
