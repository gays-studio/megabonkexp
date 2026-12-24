using System.Collections.Generic;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class KeyDisplay : MonoBehaviour
{
	public RawImage background;

	public TextMeshProUGUI text;

	public TextSizer textSizer;

	public RawImage glyph;

	private static Dictionary<KeyCode, string> buttonMappings;

	public void SetKey(KeyCode key)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219936C) is corrupt (Mismatched instance parameter. Expecting an instance of ControllerManager, actually {'local3' (type System.Int32)}) and cannot be created as IL.");
	}

	private void SetGlyph(Texture glyphTexture)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21993AE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetNonGlyph(KeyCode keycode)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2199481) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219977E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static string GetKeyName(KeyCode key)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2199660) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public static string GetControllerButtonName(KeyCode keycode)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2199845) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	static KeyDisplay()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21999C2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
