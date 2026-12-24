using System.Collections.Generic;
using Assets.Scripts.Managers;
using UnityEngine;

public class HatSelectionPopupWindow : Window
{
	public HatSelection hatSelection;

	private List<MyButtonHat> hatButtons;

	public GameObject hatButtonPrefab;

	private HatData selectedHatBeforeOpenWindow;

	public MyButton b_hats;

	private HatData hatDataHover;

	public RectTransform windowRect;

	private new void Update()
	{
		base.Update();
		if (Input.GetKeyDown(KeyCode.Mouse0) && !RectTransformUtility.RectangleContainsScreenPoint(windowRect, Input.mousePosition, null))
		{
			CloseWindow();
		}
	}

	public void FindStartButton(HatData hatData)
	{
		if (hatButtons == null)
		{
			return;
		}
		startBtn = hatButtons[0];
		foreach (MyButtonHat hatButton in hatButtons)
		{
			if (hatButton.hatData == hatData)
			{
				startBtn = hatButton;
				break;
			}
		}
		foreach (MyButtonHat hatButton2 in hatButtons)
		{
			if (hatButton2.hatData == hatData)
			{
				hatButton2.SetSelected(true);
			}
			else
			{
				hatButton2.SetSelected(false);
			}
		}
	}

	public void RefreshHatButtons(List<HatData> availableHats, HatData selectedHat)
	{
		if (hatButtons == null)
		{
			hatButtons = new List<MyButtonHat>();
			hatButtons.Add(hatButtonPrefab.GetComponent<MyButtonHat>());
		}
		for (int i = 0; i < availableHats.Count; i++)
		{
			if (i >= hatButtons.Count)
			{
				MyButtonHat component = UnityEngine.Object.Instantiate(hatButtonPrefab, hatButtonPrefab.transform.parent).GetComponent<MyButtonHat>();
				hatButtons.Add(component);
			}
			hatButtons[i].Set(availableHats[i]);
			if (availableHats[i] == selectedHat)
			{
				startBtn = hatButtons[i];
				hatButtons[i].SetSelected(true);
			}
			else
			{
				hatButtons[i].SetSelected(false);
			}
		}
		FindAllButtonsInWindow();
	}

	public void HoverButton(HatData hatData)
	{
		hatDataHover = hatData;
		hatSelection.HoverHat(hatData);
	}

	public void StopHoverButton(HatData hatData)
	{
		if (!(hatDataHover != hatData))
		{
			hatDataHover = null;
			hatSelection.HoverHat(selectedHatBeforeOpenWindow);
		}
	}

	public void ClickButton(HatData hatData)
	{
		selectedHatBeforeOpenWindow = hatData;
		hatSelection.SelectHat(hatData);
		CloseWindow();
	}

	private void CloseWindow()
	{
		base.gameObject.SetActive(false);
	}

	private new void OnDisable()
	{
		base.OnDisable();
		hatSelection.HoverHat(selectedHatBeforeOpenWindow);
		ButtonManager.ForceHoverButton(b_hats);
	}
}
