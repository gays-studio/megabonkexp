using TMPro;
using UnityEngine;

public class TooltipNew : MonoBehaviour
{
	public Transform tooltipTransform;

	public TextMeshProUGUI t_tip;

	public TextSizer textSizer;

	public void Set(string text, RectTransform uiElement)
	{
		tooltipTransform.gameObject.SetActive(true);
		Vector3[] array = new Vector3[4];
		uiElement.GetWorldCorners(array);
		tooltipTransform.position = (array[1] + array[2]) * 0.5f;
		t_tip.text = text;
		textSizer.Refresh();
		textSizer.Recalculate();
	}

	public void Hide()
	{
		tooltipTransform.gameObject.SetActive(false);
	}
}
