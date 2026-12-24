using Assets.Scripts.UI.Localization;
using Rewired;
using TMPro;
using UnityEngine;

public class SettingsCurrentController : MonoBehaviour
{
	public TextMeshProUGUI t_controller;

	private void Awake()
	{
		MyInputManager.A_SetCurrentController += OnControllerChange;
	}

	private void OnDestroy()
	{
		MyInputManager.A_SetCurrentController -= OnControllerChange;
	}

	private void OnControllerChange(Controller c)
	{
		Refresh();
	}

	private void OnEnable()
	{
		Refresh();
	}

	private void Refresh()
	{
		if (MyInputManager.currentController == null)
		{
			t_controller.text = LocalizationUtility.GetLocalizedString("MainMenuOther", "NONE");
		}
		else
		{
			t_controller.text = MyInputManager.currentController.name;
		}
	}
}
