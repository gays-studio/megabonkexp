using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

public class SelectionGroupToggleSingleButton : MyButton
{
	public GameObject[] enableOnSelect;

	public GameObject unselectableOverlay;

	public bool canSelect
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23B6BF3) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		set
		{
		}
	}

	public bool isSelected
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23B6C13) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public void Select()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23B68F4) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void Deselect()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23B6784) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23B6C30) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23B6C40) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
	}

	public void CanSelect(bool b)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23AF13D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public SelectionGroupToggleSingleButton()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23B6C60) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
