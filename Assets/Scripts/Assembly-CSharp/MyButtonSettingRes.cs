using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class MyButtonSettingRes : MyButton
{
	public MaskableGraphic background;

	public Color defaultColor;

	public Color hoverColor;

	public static Action A_Clicked;

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2391BAB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2391BEB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
	}

	public MyButtonSettingRes()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2391C70) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
