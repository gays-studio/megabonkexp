using System.Collections.Generic;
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
		if (ControllerManager.Instance.GetGlyph(key, out var glyphTexture))
		{
			SetGlyph(glyphTexture);
		}
		else
		{
			SetNonGlyph(key);
		}
	}

	private void SetGlyph(Texture glyphTexture)
	{
		background.gameObject.SetActive(false);
		glyph.gameObject.SetActive(true);
		glyph.texture = glyphTexture;
		glyph.gameObject.SetActive(true);
	}

	private void SetNonGlyph(KeyCode keycode)
	{
		background.gameObject.SetActive(true);
		glyph.gameObject.SetActive(false);
		text.text = GetKeyName(keycode);
		Invoke("Refresh", Time.deltaTime);
		textSizer.Recalculate();
		textSizer.Refresh();
		text.ForceMeshUpdate();
		textSizer.Recalculate();
		textSizer.Refresh();
	}

	private void Refresh()
	{
		background.rectTransform.sizeDelta = text.rectTransform.sizeDelta;
	}

	public static string GetKeyName(KeyCode key)
	{
		string text = key.ToString();
		if (text == "-1")
		{
			return "MWheel Down";
		}
		if (text == "-2")
		{
			return "MWheel Up";
		}
		if (text.StartsWith("Mouse") && int.TryParse(text.Substring("Mouse".Length), out var result))
		{
			text = $"Mouse{result + 1}";
		}
		return text.Replace("Alpha", "");
	}

	public static string GetControllerButtonName(KeyCode keycode)
	{
		string text = keycode.ToString();
		if (text.StartsWith("Joystick") && buttonMappings.TryGetValue(keycode, out var value))
		{
			return value;
		}
		return text;
	}

	static KeyDisplay()
	{
		buttonMappings = new Dictionary<KeyCode, string>
		{
			{
				KeyCode.JoystickButton0,
				"A"
			},
			{
				KeyCode.JoystickButton1,
				"B"
			},
			{
				KeyCode.JoystickButton2,
				"X"
			},
			{
				KeyCode.JoystickButton3,
				"Y"
			},
			{
				KeyCode.JoystickButton4,
				"LB"
			},
			{
				KeyCode.JoystickButton5,
				"RB"
			},
			{
				KeyCode.JoystickButton6,
				"Back"
			},
			{
				KeyCode.JoystickButton7,
				"Start"
			},
			{
				KeyCode.JoystickButton8,
				"L3"
			},
			{
				KeyCode.JoystickButton9,
				"R3"
			},
			{
				KeyCode.JoystickButton10,
				"LT"
			},
			{
				KeyCode.JoystickButton11,
				"RT"
			}
		};
	}
}
