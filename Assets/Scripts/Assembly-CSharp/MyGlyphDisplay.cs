using System.Linq;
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

	public bool autoHeight = true;

	public bool autoWidth = true;

	private ActionElementMap elementMap;

	public void Hover(bool isHovering)
	{
		hoverOverlay.SetActive(isHovering);
	}

	public void SetAction(string action)
	{
		Player player = MyInputManager.GetPlayer();
		Controller lastActiveController = MyInputManager.GetLastActiveController();
		ActionElementMap actionElementMap = player.controllers.maps.GetMap(lastActiveController, "Default", "Default")?.GetElementMapsWithAction(action)?.FirstOrDefault();
		Set(actionElementMap);
	}

	public void Set(ActionElementMap elementMap)
	{
		if (rectTransform == null)
		{
			rectTransform = GetComponent<RectTransform>();
		}
		this.elementMap = elementMap;
		if (elementMap == null)
		{
			i_glyph.enabled = false;
			t_text.enabled = false;
		}
		else
		{
			RefreshGlyphSize();
		}
	}

	private void RefreshGlyphSize()
	{
		if (elementMap == null)
		{
			return;
		}
		Sprite sprite = (Sprite)elementMap.elementIdentifierGlyph;
		t_text.enabled = sprite == null;
		i_glyph.enabled = sprite != null;
		if (sprite != null)
		{
			i_glyph.sprite = sprite;
			Vector2 sizeDelta = i_glyph.rectTransform.sizeDelta;
			Vector2 sizeDelta2 = sizeDelta;
			if (autoHeight && sizeDelta.y > 60f)
			{
				float num = 60f / sizeDelta.y;
				sizeDelta2 = new Vector2(sizeDelta.x * num, 60f);
			}
			if (autoWidth && sizeDelta.x > 245f)
			{
				float num2 = 245f / sizeDelta.x;
				sizeDelta2 = new Vector2(245f, sizeDelta.y * num2);
			}
			i_glyph.rectTransform.sizeDelta = sizeDelta2;
		}
		else
		{
			t_text.text = elementMap.elementIdentifierName;
		}
	}
}
