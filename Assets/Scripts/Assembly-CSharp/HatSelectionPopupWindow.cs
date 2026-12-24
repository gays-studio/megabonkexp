using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

public class HatSelectionPopupWindow : Window
{
	public HatSelection hatSelection;

	private List<MyButtonHat> hatButtons;

	public GameObject hatButtonPrefab;

	private HatData selectedHatBeforeOpenWindow;

	public MyButton b_hats;

	private HatData hatDataHover;

	public RectTransform windowRect;

	private new void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23ADD97) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void FindStartButton(HatData hatData)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23AD6E5) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public void RefreshHatButtons(List<HatData> availableHats, HatData selectedHat)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x23AD088) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void HoverButton(HatData hatData)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x23ADE3A) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	public void StopHoverButton(HatData hatData)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23ADF3B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void ClickButton(HatData hatData)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x23AE00A) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void CloseWindow()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23ADE13) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private new void OnDisable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23AE083) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
