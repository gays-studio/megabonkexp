using Cpp2IlInjected;
using Rewired;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyGlyphDisplay : MonoBehaviour
{
	public Image i_glyph;

	public TextMeshProUGUI t_text;

	private RectTransform rectTransform;

	public GameObject hoverOverlay;

	public bool autoHeight;

	public bool autoWidth;

	private ActionElementMap elementMap;

	public void Hover(bool isHovering)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A0138) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetAction(string action)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A32A9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void Set(ActionElementMap elementMap)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A2DE6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void RefreshGlyphSize()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A3373) is corrupt (Mismatched instance parameter. Expecting an instance of Rewired.ActionElementMap, actually {'this' (function parameter, type MyGlyphDisplay)}) and cannot be created as IL.");
	}

	public MyGlyphDisplay()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21A3540) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
