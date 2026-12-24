using Cpp2IlInjected;
using UnityEngine;

public class ControllerManager : MonoBehaviour
{
	public ControllerGlyphs controllerGlyphs;

	public static ControllerManager Instance;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B8F87) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public bool GetGlyph(KeyCode keycode, out Texture glyph)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B904F) is corrupt (Mismatched instance parameter. Expecting an instance of ControllerGlyphs, actually {'this' (function parameter, type ControllerManager)}) and cannot be created as IL.");
	}
}
