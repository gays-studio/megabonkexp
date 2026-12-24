using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class MyButtonResolution : MyButton
{
	public TextMeshProUGUI t_resolution;

	public GameObject selected;

	private int value;

	private new void Awake()
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x239117C) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23912B3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void SetResolution(Resolution resolution, bool isSelected, int value)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23913C1) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Resolution, actually {'this' (function parameter, type MyButtonResolution)}) and cannot be created as IL.");
	}

	public void ClickButton()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23914DB) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void Select()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2391618) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Deselect()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2391648) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnResolutionChanged(int resIndex)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x239167B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void StartHover()
	{
	}

	public override void StopHover()
	{
	}

	protected override void OnClick()
	{
	}

	public MyButtonResolution()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2391700) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
