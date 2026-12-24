using System.Collections.Generic;
using Assets.Scripts.Utility;
using Assets.Scripts.Utility.Controllers;
using UnityEngine;

public class ControllerGlyphs : MonoBehaviour
{
	public List<InputGlyph> xboxGlyphs;

	public List<InputGlyph> playstationGlyphs;

	public List<InputGlyph> pcGlyphs;

	public Dictionary<KeyCode, Texture> xboxGlyphsDict = new Dictionary<KeyCode, Texture>();

	public Dictionary<KeyCode, Texture> playstationGlyphsDict = new Dictionary<KeyCode, Texture>();

	public Dictionary<KeyCode, Texture> pcGlyphsDict = new Dictionary<KeyCode, Texture>();

	public void Init()
	{
		foreach (InputGlyph xboxGlyph in xboxGlyphs)
		{
			xboxGlyphsDict[xboxGlyph.keycode] = xboxGlyph.glyph;
		}
		foreach (InputGlyph playstationGlyph in playstationGlyphs)
		{
			playstationGlyphsDict[playstationGlyph.keycode] = playstationGlyph.glyph;
		}
		foreach (InputGlyph pcGlyph in pcGlyphs)
		{
			pcGlyphsDict[pcGlyph.keycode] = pcGlyph.glyph;
		}
	}

	public Texture GetGlyph(EControllerType controller, KeyCode keycode)
	{
		Dictionary<KeyCode, Texture> dictionary = null;
		switch (controller)
		{
		case EControllerType.Xbox:
		case EControllerType.SteamDeck:
			dictionary = xboxGlyphsDict;
			break;
		case EControllerType.Playstation:
			dictionary = playstationGlyphsDict;
			break;
		case EControllerType.PC:
			dictionary = pcGlyphsDict;
			break;
		}
		if (dictionary == null)
		{
			MyLogger.LogError("No controller glyph mapping found for " + controller);
			return null;
		}
		if (dictionary.ContainsKey(keycode))
		{
			return dictionary[keycode];
		}
		return null;
	}
}
