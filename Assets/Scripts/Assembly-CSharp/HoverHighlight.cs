using UnityEngine;
using UnityEngine.UI;

public class HoverHighlight : MonoBehaviour
{
	public Color defaultColor;

	public Color highlightColor;

	private MaskableGraphic graphic;

	private RectTransform rectTransform;

	private bool mouseOver;

	private void Awake()
	{
		graphic = GetComponent<MaskableGraphic>();
		rectTransform = graphic.GetComponent<RectTransform>();
	}

	private void Update()
	{
		CustomPointerHandler();
	}

	private void CustomPointerHandler()
	{
		if (rectTransform.rect.Contains(rectTransform.InverseTransformPoint(Input.mousePosition)))
		{
			if (!mouseOver)
			{
				OnPointerEnter();
			}
		}
		else if (mouseOver)
		{
			OnPointerExit();
		}
	}

	private void OnPointerEnter()
	{
		mouseOver = true;
		graphic.color = highlightColor;
	}

	private void OnPointerExit()
	{
		mouseOver = false;
		graphic.color = defaultColor;
	}
}
