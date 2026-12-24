using System;
using Assets.Scripts.Settings___Saves.SaveFiles;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SliderSetting : BetterSetting
{
	public TMP_InputField valueText;

	public Slider slider;

	private bool useWholeNumbers;

	public override void SetSetting(Action<string, object, CFSettings> saveAction, string settingName, object currentValue, Settings settings, CFSettings cfSettings)
	{
		base.SetSetting(saveAction, settingName, currentValue, settings, cfSettings);
		useWholeNumbers = ConfigSettingsUtility.GetSliderWholeNumbers(settingName);
		slider.wholeNumbers = useWholeNumbers;
		valueText.contentType = (useWholeNumbers ? TMP_InputField.ContentType.IntegerNumber : TMP_InputField.ContentType.DecimalNumber);
		ConfigSettingsUtility.GetSliderRange(settingName, out var min, out var max);
		slider.minValue = min;
		slider.maxValue = max;
		ShowValue();
	}

	public void UpdateValueSlider()
	{
		_settingValue = slider.value;
		valueText.text = _settingValue.ToString();
		ShowValue();
		SaveValue();
	}

	public void UpdateValueInputField()
	{
		float value = float.Parse(valueText.text);
		_settingValue = Mathf.Clamp(value, slider.minValue, slider.maxValue);
		slider.value = GetValue();
		ShowValue();
		SaveValue();
	}

	public override void ControllerInputDir(int dir, float multiplier)
	{
		if (IsDisabled())
		{
			return;
		}
		float num;
		if (useWholeNumbers)
		{
			num = 1f;
		}
		else
		{
			num = ConfigSettingsUtility.GetSliderIncrement(_settingName);
			if (num == -1f)
			{
				num = (slider.maxValue - slider.minValue) / 100f;
			}
			num *= multiplier;
		}
		slider.value = Mathf.Clamp(slider.value + num * (float)dir, slider.minValue, slider.maxValue);
		UpdateValueSlider();
	}

	private float GetValue()
	{
		return (float)_settingValue;
	}

	protected override void ShowValue()
	{
		float value = GetValue();
		valueText.SetTextWithoutNotify(useWholeNumbers ? $"{value:N0}" : $"{value:F2}");
		slider.SetValueWithoutNotify(value);
	}
}
