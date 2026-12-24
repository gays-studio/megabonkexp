using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

public class ToolTipObject : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[TextArea]
	public string text;

	private float hoverTimeForShow;

	private float startedHoveringTime;

	private bool hovering;

	private bool showed;

	public void OnPointerEnter(PointerEventData eventData)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B0D4A) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B0D97) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21B0E24) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void CloseTooltip()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21B0E84) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void OnDisable()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21B0EE4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public ToolTipObject()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21B0F20) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
