using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

public class SelectionGroupToggleSingle : MonoBehaviour
{
	public Action<SelectionGroupToggleSingleButton> A_ButtonSelected;

	public int startIndex;

	public bool canSelectMultiple;

	public bool canSelectNothing;

	public bool selectDefaultOnAwake;

	private SelectionGroupToggleSingleButton lastButton;

	private List<SelectionGroupToggleSingleButton> buttons;

	private HashSet<SelectionGroupToggleSingleButton> registeredButtons;

	public List<SelectionGroupToggleSingleButton> selectedButtons
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23B6654) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x23B6664) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23B66BC) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnTransformChildrenChanged()
	{
		FindButtons();
	}

	public void FindButtons()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23AAE3E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void SelectButton(SelectionGroupToggleSingleButton btn)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23B680D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void DeselectButton(SelectionGroupToggleSingleButton btn)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B69A5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetNone()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23AA39F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnButtonSelect(SelectionGroupToggleSingleButton newBtn)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23B6A69) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public SelectionGroupToggleSingleButton GetButton(int index)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23AB856) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public void ForceSelect(int index)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23AC319) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public int GetSelectedIndex()
	{
		throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x23AC69D) is corrupt (Local local2 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
	}

	public SelectionGroupToggleSingle()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23B6B47) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
