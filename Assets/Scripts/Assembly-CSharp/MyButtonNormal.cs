using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class MyButtonNormal : MyButton
{
	public MaskableGraphic background;

	public Color defaultColor;

	public Color hoverColor;

	private bool colorInited;

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x23900C9) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2390239) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetColor(Color c)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x239018F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
	}

	public MyButtonNormal()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2390300) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
