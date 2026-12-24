using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GlyphContainer : MonoBehaviour
{
	public RawImage glyph;

	public TextMeshProUGUI manualText;

	public GameObject manualParent;

	public TextSizer textSizer;

	public void Set(KeyCode keycode)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B914A) is corrupt (Mismatched instance parameter. Expecting an instance of ControllerManager, actually {'this' (function parameter, type GlyphContainer)}) and cannot be created as IL.");
	}

	private void SetGlyph(Texture texture)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B91EE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetNonGlyph(KeyCode keycode)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B9274) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type GlyphContainer)}) and cannot be created as IL.");
	}
}
