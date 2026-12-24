using System;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Cpp2IlInjected;
using TMPro;
using UnityEngine.UI;

public class SliderSetting : BetterSetting
{
	public TMP_InputField valueText;

	public Slider slider;

	private bool useWholeNumbers;

	public override void SetSetting(Action<string, object, CFSettings> saveAction, string settingName, object currentValue, Settings settings, CFSettings cfSettings)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A3E4D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (5)) and cannot be created as IL.");
	}

	public void UpdateValueSlider()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A3F21) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void UpdateValueInputField()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A3FFE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void ControllerInputDir(int dir, float multiplier)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A41A2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private float GetValue()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A411B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void ShowValue()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21A432A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
