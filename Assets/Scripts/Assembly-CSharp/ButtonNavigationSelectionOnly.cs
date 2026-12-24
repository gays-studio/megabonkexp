using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class ButtonNavigationSelectionOnly : MonoBehaviour
{
	private MyButtonTabs[] buttons;

	public int current;

	public float cooldown;

	private float lastPressedTime;

	public Action<int> A_ButtonSelected;

	public int startButton;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2193F86) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Init()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2193FF3) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void ReInit()
	{
	}

	public void ButtonPressed(int index, bool force = false)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2194131) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool CanPress()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2194246) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public Button GetSelectedButton()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2194268) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public int GetNumButtons()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2194298) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public ButtonNavigationSelectionOnly()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21942B0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
