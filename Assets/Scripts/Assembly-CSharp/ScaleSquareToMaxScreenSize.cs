using UnityEngine;
using UnityEngine.UI;

public class ScaleSquareToMaxScreenSize : MonoBehaviour
{
	private RectTransform rect;

	public CanvasScaler canvasScaler;

	private void OnEnable()
	{
		if (rect == null)
		{
			rect = GetComponent<RectTransform>();
		}
		Vector2 referenceResolution = canvasScaler.referenceResolution;
		if ((float)Screen.width / (float)Screen.height > 1f)
		{
			rect.sizeDelta = new Vector2(referenceResolution.x, referenceResolution.x);
		}
		else
		{
			rect.sizeDelta = new Vector2(referenceResolution.y, referenceResolution.y);
		}
	}
}
