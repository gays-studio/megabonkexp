using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class TooltipNew : MonoBehaviour
{
	public Transform tooltipTransform;

	public TextMeshProUGUI t_tip;

	public TextSizer textSizer;

	public void Set(string text, RectTransform uiElement)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B0F6D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void Hide()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B1078) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
