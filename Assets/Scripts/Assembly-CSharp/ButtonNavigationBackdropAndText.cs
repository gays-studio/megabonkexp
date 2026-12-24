using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonNavigationBackdropAndText : MonoBehaviour, IButton, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	public MaskableGraphic overlay;

	public MaskableGraphic overlay_disabled;

	public MaskableGraphic text;

	public GameObject associatedContent;

	public bool isTabSelectable;

	[Range(0.5f, 2f)]
	public float overlayMultiplier;

	private Vector3 desiredScale;

	private Color textDefaultColor;

	private Color textSelectedColor;

	private Color c_overlayDefault;

	private Color c_overlayHover;

	private Color c_overlaySelected;

	private bool selected;

	private Button button;

	public void Select()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B71F6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void Deselect(IButton newButton)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B72FA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public Button GetButton()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B747D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public GameObject GetAssociatedContent()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23B74C4) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public bool IsTabSelectable()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23B74D3) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23B74E8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23B7598) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void OnPointerClick(PointerEventData eventData)
	{
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B762C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void Enable()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B7716) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void Disable()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B77A6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public bool IsEnabled()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B7811) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public ButtonNavigationBackdropAndText()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23B7834) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
