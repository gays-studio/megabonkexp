using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class HoverHighlight : MonoBehaviour
{
	public Color defaultColor;

	public Color highlightColor;

	private MaskableGraphic graphic;

	private RectTransform rectTransform;

	private bool mouseOver;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23A07A9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		CustomPointerHandler();
	}

	private void CustomPointerHandler()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A0811) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnPointerEnter()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23A08F4) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnPointerExit()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23A0934) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
