using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class MyButtonSetting : MyButton
{
	public BetterSetting betterSetting;

	public MaskableGraphic background;

	public Color defaultColor;

	public Color hoverColor;

	public Action A_StartHover;

	public Action A_StopHover;

	private float nextUpdateTime;

	private int holdingDir;

	private float cooldownTimer;

	private float multiplier;

	private float canUseHorizontalTime;

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239171B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void ResetCanUseHorizontalTime()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23917D6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23917FB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
	}

	private new void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2391896) is corrupt (Mismatched instance parameter. Expecting an instance of BetterSetting, actually {'this' (function parameter, type MyButtonSetting)}) and cannot be created as IL.");
	}

	private void ResetCooldown()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23917B7) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public MyButtonSetting()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2391AC0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
