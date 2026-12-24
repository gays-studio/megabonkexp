using Assets.Scripts.Settings___Saves.SaveFiles;
using TMPro;

public class BetterDropdownSetting : BetterSetting
{
	public TextMeshProUGUI title;

	public MyButton resButton;

	public override void ControllerInputDir(int dir, float multiplier)
	{
		resButton.GetButton().onClick.Invoke();
	}

	protected override void OnSetting()
	{
	}

	public void ValueChanged()
	{
		SaveValue();
	}

	protected override void ShowValue()
	{
		if (GetValue() < 0 || GetValue() >= options.Length)
		{
			title.text = "?";
		}
		else
		{
			title.text = ConfigSettingsUtility.GetSettingEnumLocalized(options[GetValue()]);
		}
	}

	private int GetValue()
	{
		return (int)_settingValue;
	}
}
