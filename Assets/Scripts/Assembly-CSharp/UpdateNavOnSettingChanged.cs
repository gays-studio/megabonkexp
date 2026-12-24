using System;
using Assets.Scripts.UI.Menu.Windows;
using UnityEngine;

public class UpdateNavOnSettingChanged : MonoBehaviour
{
	public TabsExplicitNavigation navigation;

	public AutoScrollRect autoScrollRect;

	private void Awake()
	{
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Combine(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdated));
	}

	private void OnDestroy()
	{
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Remove(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdated));
	}

	private void OnEnable()
	{
		Refresh();
	}

	private void OnSettingUpdated(string settingName, object o1, object o2)
	{
		if (settingName == "show_advanced_settings")
		{
			Invoke("Refresh", 0f);
		}
	}

	private void Refresh()
	{
		navigation.Refresh();
		autoScrollRect.ManualRefresh();
	}

	private void OnValidate()
	{
		navigation = GetComponent<TabsExplicitNavigation>();
	}
}
