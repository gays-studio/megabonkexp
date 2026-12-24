using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FadeInOnEnable : MonoBehaviour
{
	public RawImage cg;

	public TextMeshProUGUI text;

	private void OnEnable()
	{
		cg.CrossFadeAlpha(0f, 0f, ignoreTimeScale: true);
		cg.CrossFadeAlpha(1f, 0.2f, ignoreTimeScale: true);
		text.transform.localScale = Vector3.zero;
	}

	private void Update()
	{
		text.transform.localScale = Vector3.Lerp(text.transform.localScale, Vector3.one, Time.deltaTime * 15f);
	}
}
