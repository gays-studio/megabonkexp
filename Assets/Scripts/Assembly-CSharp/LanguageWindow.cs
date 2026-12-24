using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

public class LanguageWindow : Window
{
	public GameObject languageButtonPrefab;

	public SelectionGroupToggleSingle selectionGroup;

	private List<SelectionGroupToggleSingleButton> buttons;

	private new void Awake()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21AD443) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private new void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21AD677) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private new void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21AD893) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private new void OnEnable()
	{
		WindowManager.WindowOpened(this);
		Refresh();
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21ADC63) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnLanguageSelected(SelectionGroupToggleSingleButton btn)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21AE3EC) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public LanguageWindow()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21AE5A9) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
