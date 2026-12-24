using System.Collections.Generic;
using Assets.Scripts.Settings___Saves.SaveFiles;
using UnityEngine;

public class ResolutionWindow : Window
{
	public GameObject resolutionButtonPrefab;

	private List<MyButtonResolution> resolutionButtons;

	private new void OnEnable()
	{
		Refresh();
		savedBtn = resolutionButtons[0];
		base.OnEnable();
	}

	private void Refresh()
	{
		Resolution[] myResolutions = ConfigSettingsUtility.GetMyResolutions();
		int resolution = SaveManager.Instance.config.cfVideoSettings.resolution;
		if (resolutionButtons.Count <= 0)
		{
			resolutionButtons.Add(resolutionButtonPrefab.GetComponent<MyButtonResolution>());
		}
		foreach (MyButtonResolution resolutionButton in resolutionButtons)
		{
			resolutionButton.gameObject.SetActive(false);
		}
		for (int i = 0; i < myResolutions.Length; i++)
		{
			if (i >= resolutionButtons.Count)
			{
				MyButtonResolution component = UnityEngine.Object.Instantiate(resolutionButtonPrefab, resolutionButtonPrefab.transform.parent).GetComponent<MyButtonResolution>();
				resolutionButtons.Add(component);
			}
			resolutionButtons[i].gameObject.SetActive(true);
			resolutionButtons[i].SetResolution(myResolutions[i], resolution == i, i);
			savedBtn = resolutionButtons[i];
		}
	}

	public ResolutionWindow()
	{
		resolutionButtons = new List<MyButtonResolution>();
	}
}
