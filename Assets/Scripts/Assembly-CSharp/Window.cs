using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

public class Window : MonoBehaviour
{
	protected MyButton savedBtn;

	public MyButton startBtn;

	public bool alwaysUseStartBtn;

	public float openDelay;

	public List<MyButton> allButtons;

	public HashSet<GameObject> allButtonsHashed;

	private bool isFocused;

	public static Action A_WindowOpenedFirstTime;

	private float lastHadButtonTime;

	protected void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21AD563) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	protected void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21AD9B3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void FindAllButtonsInWindow()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219C1FE) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	protected void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21AD80D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected void OnEnable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21ADADE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected void OnDisable()
	{
		//IL_000f: Expected O, but got I4
		WindowManager.WindowClosed(this);
		int num = 0;
		CancelInvoke((string)num);
	}

	public void Close()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21AF988) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnButtonHover(MyButton btn)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21AFA1A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void FocusWindow()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21AFADA) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void DelayedButtonFocus()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21AFC92) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void UnfocusWindow()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21AFD5A) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	protected void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21AFE99) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public Window()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21AE629) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
