using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class MapEntry : MonoBehaviour
{
	public RawImage mapIcon;

	public GameObject locked;

	public GameObject notificationIcon;

	public SelectionGroupToggleSingleButton buttonScript;

	public TextMeshProUGUI t_description;

	public TextMeshProUGUI t_name;

	public MapData mapData { get; private set; }

	private void Awake()
	{
		MapSelectionUi.A_MapSelected += OnMapSelected;
		LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
	}

	private void OnDestroy()
	{
		MapSelectionUi.A_MapSelected -= OnMapSelected;
		LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
	}

	private void OnLocaleChanged(Locale obj)
	{
		Set(mapData);
	}

	private void OnMapSelected(SelectionGroupToggleSingleButton arg1, MapData arg2)
	{
		if (mapData.eMap == arg2.eMap && notificationIcon.activeSelf)
		{
			SaveManager.Instance.progression.newMaps.Remove(mapData.GetInternalName());
			notificationIcon.SetActive(false);
		}
	}

	public void Set(MapData mapData)
	{
		this.mapData = mapData;
		mapIcon.texture = mapData.mapIconBig;
		t_name.text = "??";
		if (mapData.GetUnlockRequirement() != null && !mapData.GetUnlockRequirement().IsCompleted())
		{
			t_description.text = "Unlock requirement:<size=85%>\n" + mapData.GetUnlockRequirement().GetUnlockRequirement();
			locked.SetActive(true);
		}
		else
		{
			t_name.text = mapData.GetName();
			t_description.text = mapData.GetDescription();
			locked.SetActive(false);
			notificationIcon.SetActive(SaveManager.Instance.progression.newMaps.Contains(mapData.GetInternalName()));
		}
		buttonScript.CanSelect(!locked.activeSelf);
	}
}
