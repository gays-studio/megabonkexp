using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScalingEntry : MonoBehaviour
{
	public TextMeshProUGUI t_text;

	public RawImage parentSquare;

	public RawImage timeSquare;

	public RawImage stageSquare;

	public RawImage finalSwarmSquare;

	public void Set(string text, float timeM, float stageM, float finalM)
	{
		t_text.text = text;
		float num = timeM + stageM + finalM;
		float x = parentSquare.rectTransform.sizeDelta.x;
		timeSquare.rectTransform.sizeDelta = new Vector2(timeM * x / num, parentSquare.rectTransform.sizeDelta.y);
		float num2 = 0f + timeSquare.rectTransform.sizeDelta.x;
		stageSquare.rectTransform.sizeDelta = new Vector2(stageM * x / num, parentSquare.rectTransform.sizeDelta.y);
		stageSquare.rectTransform.anchoredPosition = new Vector2(num2, stageSquare.rectTransform.anchoredPosition.y);
		num2 += stageSquare.rectTransform.sizeDelta.x;
		finalSwarmSquare.rectTransform.sizeDelta = new Vector2(x * finalM / num, parentSquare.rectTransform.sizeDelta.y);
		finalSwarmSquare.rectTransform.anchoredPosition = new Vector2(num2, finalSwarmSquare.rectTransform.anchoredPosition.y);
	}
}
