using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class MyButtonTabs : MyButton
{
	public MaskableGraphic background;

	public MaskableGraphic text;

	public GameObject associatedContent;

	public Color selectedColor;

	public Color defaultColor;

	private bool selected;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2391E67) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Select()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2391F96) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void Deselect(MyButtonTabs newButton)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2391EBE) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2391FF8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239206B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
	}

	public MyButtonTabs()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23920C0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
