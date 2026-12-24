using System.Collections.Generic;
using Assets.Scripts.Utility.Controllers;
using Cpp2IlInjected;
using UnityEngine;

public class ControllerGlyphs : MonoBehaviour
{
	public List<InputGlyph> xboxGlyphs;

	public List<InputGlyph> playstationGlyphs;

	public List<InputGlyph> pcGlyphs;

	public Dictionary<KeyCode, Texture> xboxGlyphsDict;

	public Dictionary<KeyCode, Texture> playstationGlyphsDict;

	public Dictionary<KeyCode, Texture> pcGlyphsDict;

	public void Init()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B8985) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public Texture GetGlyph(EControllerType controller, KeyCode keycode)
	{
		throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x21B8D83) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public ControllerGlyphs()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21B8E8D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
