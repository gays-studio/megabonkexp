using System;
using Assets.Scripts.UI.Localization;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class FpsLimitSetting : MonoBehaviour
{
	private BetterSetting betterSetting;

	private void Start()
	{
		betterSetting = GetComponent<BetterSetting>();
		Refresh();
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Combine(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdated));
		LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
	}

	private void OnDestroy()
	{
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Remove(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdated));
		LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
	}

	private void OnSettingUpdated(string settingName, object oldValue, object newValue)
	{
		if (settingName == "vsync")
		{
			Refresh();
		}
	}

	private void OnLocaleChanged(Locale locale)
	{
		Refresh();
	}

	private void Refresh()
	{
		if (!(SaveManager.Instance == null) && SaveManager.Instance.config != null)
		{
			if (SaveManager.Instance.config.cfVideoSettings.vsync != 0)
			{
				string disableText = LocalizationUtility.GetLocalizedStringReference("Other", "REQUIRES").GetLocalizedString() + ": " + LocalizationUtility.GetLocalizedStringReference("SettingsVideo", "vsync").GetLocalizedString() + " - " + LocalizationUtility.GetLocalizedStringReference("SettingEnums", "Off").GetLocalizedString();
				betterSetting.Disable(disableText);
			}
			else
			{
				betterSetting.Enable();
			}
		}
	}
}
