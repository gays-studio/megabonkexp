using Assets.Scripts.Settings___Saves.SaveFiles;
using TMPro;
using UnityEngine;

public class EnumSetting : BetterSetting
{
	public TextMeshProUGUI valueText;

	public void UpdateValue(int dir)
	{
		int num = (int)_settingValue + dir;
		if (num >= 0 && num < options.Length)
		{
			_settingValue = num;
			ShowValue();
			SaveValue();
		}
	}

	public override void ControllerInputDir(int dir, float multiplier)
	{
		UpdateValue(dir);
	}

	protected override void ShowValue()
	{
		if (options.Length == 0 || (int)_settingValue < 0 || (int)_settingValue >= options.Length)
		{
			Debug.LogError($"Setting {_settingName} has invalid value. Value: {(int)_settingValue}, options length: {options.Length}");
			return;
		}
		valueText.text = ConfigSettingsUtility.GetSettingEnumLocalized(options[(int)_settingValue]) + "\n<size=45%>";
		for (int i = 0; i < options.Length; i++)
		{
			if (i == (int)_settingValue)
			{
				valueText.text += "<sprite name=\"CircleFilled\">";
			}
			else
			{
				valueText.text += "<sprite name=\"CircleHollow\">";
			}
			if (i != options.Length - 1)
			{
				valueText.text += "  ";
			}
		}
	}

	private int GetValue()
	{
		return (int)_settingValue;
	}
}
