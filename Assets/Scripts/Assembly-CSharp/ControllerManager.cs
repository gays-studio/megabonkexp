using Assets.Scripts.Utility.Controllers;
using UnityEngine;

public class ControllerManager : MonoBehaviour
{
	public ControllerGlyphs controllerGlyphs;

	public static ControllerManager Instance;

	private void Awake()
	{
		if (Instance != null)
		{
			Destroy(gameObject);
			return;
		}
		Instance = this;
		controllerGlyphs.Init();
	}

	public bool GetGlyph(KeyCode keycode, out Texture glyph)
	{
		glyph = controllerGlyphs.GetGlyph(EControllerType.Xbox, keycode);
		if (glyph == null)
		{
			glyph = controllerGlyphs.GetGlyph(EControllerType.PC, keycode);
		}
		return glyph != null;
	}
}
