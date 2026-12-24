using System;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyButtonMap : MyButton
{
	public GameObject hoverOverlay;

	public TextMeshProUGUI t_name;

	public RawImage i_icon;

	public MapData mapData;

	public static Action<MyButtonMap> A_Confirm;

	public static Action<MyButtonMap> A_Select;

	public void SetMap(MapData data)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238FE91) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x238FF70) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x238FFC1) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
	}

	private new void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239002B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public MyButtonMap()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23900A0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
