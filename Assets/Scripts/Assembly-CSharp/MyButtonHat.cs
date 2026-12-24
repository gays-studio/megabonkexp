using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MyButtonHat : MyButton, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public HatSelectionPopupWindow hatSelectionPopupWindow;

	public RawImage background;

	public Color defaultColor;

	public Color selectedColor;

	public RawImage i_hatIcon;

	public Texture noHatTexture;

	public HatData hatData;

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x238FC64) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x238FC90) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238FCAB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Set(HatData hatData)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238FD2C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetSelected(bool selected)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238FD8B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		throw new AnalysisFailedException("No IL was generated.");
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		throw new AnalysisFailedException("No IL was generated.");
	}

	public MyButtonHat()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x238FE10) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
