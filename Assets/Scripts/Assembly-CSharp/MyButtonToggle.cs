using System;
using Cpp2IlInjected;
using UnityEngine;

public class MyButtonToggle : MyButton
{
	public Action<bool> A_Toggled;

	public GameObject toggleIcon;

	public void Set(bool on)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23B1B98) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public bool IsOn()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23B1BB8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void StartHover()
	{
	}

	public override void StopHover()
	{
	}

	protected override void OnClick()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23B1BFB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
