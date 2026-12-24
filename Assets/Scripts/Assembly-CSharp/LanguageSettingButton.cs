using System;
using UnityEngine;

public class LanguageSettingButton : MonoBehaviour
{
	public BetterSetting betterSetting;

	private void Awake()
	{
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Combine(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdated));
	}

	private void OnDestroy()
	{
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Remove(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdated));
	}

	private void OnSettingUpdated(string settingName, object oldValue, object newValue)
	{
		if (settingName == "language")
		{
			betterSetting.UpdateValue();
		}
	}
}
