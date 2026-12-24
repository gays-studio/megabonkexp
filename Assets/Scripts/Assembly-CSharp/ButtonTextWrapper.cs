using TMPro;
using UnityEngine;

public class ButtonTextWrapper : MonoBehaviour
{
	public RectTransform rect;

	public TextMeshProUGUI t_text;

	public int paddingX = 25;

	public int paddingY = 15;

	public float yOffsetRatio = 0.1f;

	public float offsetLeftX;

	public void Refresh()
	{
		if (!(t_text == null))
		{
			Vector2 sizeDelta = t_text.rectTransform.sizeDelta;
			t_text.rectTransform.anchoredPosition = new Vector2(offsetLeftX, sizeDelta.y * yOffsetRatio);
			Vector2 sizeDelta2 = t_text.rectTransform.sizeDelta;
			rect.sizeDelta = new Vector2((float)paddingX + (float)paddingX + sizeDelta2.x, (float)paddingY + (float)paddingY + sizeDelta2.y);
		}
	}

	private void OnValidate()
	{
		if (t_text == null)
		{
			t_text = GetComponentInChildren<TextMeshProUGUI>();
		}
		if (rect == null)
		{
			rect = GetComponent<RectTransform>();
		}
		Refresh();
	}
}
