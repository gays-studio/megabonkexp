using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapMenu : MonoBehaviour
{
	public Transform mapGridParent;

	public GameObject mapPrefabUi;

	public MyButton b_confirm;

	public BackEscape windowBackEscape;

	private List<MyButtonMap> mapButtons;

	public TextMeshProUGUI t_buttonDisabledText;

	private MyButton selectedButton;

	public MapData selectedMap;

	private void Start()
	{
		mapButtons = new List<MyButtonMap>();
		mapButtons.Add(mapPrefabUi.GetComponent<MyButtonMap>());
		List<MapData> list = DataManager.Instance.maps.ToList();
		for (int i = 0; i < MyAchievements.fakeMaps; i++)
		{
			list.Add(null);
		}
		int num = 0;
		foreach (MapData item in list)
		{
			if (num >= mapButtons.Count)
			{
				MyButtonMap component = UnityEngine.Object.Instantiate(mapPrefabUi, mapGridParent).GetComponent<MyButtonMap>();
				mapButtons.Add(component);
			}
			mapButtons[num].SetMap(item);
			num++;
		}
		OnSelectMap(mapButtons[0]);
		MyButtonMap.A_Select += OnSelectMap;
		MyButtonMap.A_Confirm += OnConfirmMap;
		Invoke("RefreshArrow", 0.1f);
	}

	private void RefreshArrow()
	{
		AlwaysUi.Instance.selectionArrow.Refresh();
	}

	private void OnSelectMap(MyButtonMap mapButton)
	{
		Navigation navigation = b_confirm.GetButton().navigation;
		navigation.selectOnUp = mapButton.GetButton();
		b_confirm.GetButton().navigation = navigation;
		selectedMap = mapButton.mapData;
		windowBackEscape.enabled = true;
		selectedButton = mapButton;
		if (mapButton.mapData == null)
		{
			b_confirm.SetInteractable(interactable: false);
			t_buttonDisabledText.text = "Unavailable\nin demo :(";
		}
		else
		{
			b_confirm.SetInteractable(interactable: true);
		}
	}

	private void OnConfirmMap(MyButtonMap mapButton)
	{
		ButtonManager.ForceHoverButton(b_confirm);
		mapButton.StartHover();
		windowBackEscape.enabled = false;
		selectedButton = mapButton;
	}

	private void Update()
	{
		if (MyInputManager.GetButtonDown(MyInputManager.UICancel) && !windowBackEscape.enabled)
		{
			ButtonManager.ForceHoverButton(selectedButton);
		}
	}

	private void OnDestroy()
	{
		MyButtonMap.A_Select -= OnSelectMap;
		MyButtonMap.A_Confirm -= OnConfirmMap;
	}

	public void StartMap()
	{
	}
}
