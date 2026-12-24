using Assets.Scripts.UI;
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
		if (ControllerManager.Instance.GetGlyph(keycode, out var texture))
		{
			SetGlyph(texture);
		}
		else
		{
			SetNonGlyph(keycode);
		}
		if (textSizer != null)
		{
			textSizer.Refresh();
			textSizer.Recalculate();
			UiUtility.RebuildUi(base.transform);
		}
	}

	private void SetGlyph(Texture texture)
	{
		manualParent.SetActive(value: false);
		glyph.gameObject.SetActive(value: true);
		glyph.texture = texture;
	}

	private void SetNonGlyph(KeyCode keycode)
	{
		manualParent.SetActive(value: true);
		glyph.gameObject.SetActive(value: false);
		manualText.text = KeyDisplay.GetKeyName(keycode);
	}
}
