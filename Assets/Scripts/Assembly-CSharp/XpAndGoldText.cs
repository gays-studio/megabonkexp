using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;

public class XpAndGoldText : MonoBehaviour
{
	public string prefix;

	public TextMeshProUGUI text;

	private float timeout = 1f;

	private int amount;

	private float startFadeTime;

	private float fadeTime = 0.75f;

	private float timeToFade = 0.75f;

	public void Add(int amount)
	{
		if (amount >= 0)
		{
			if (!base.gameObject.activeInHierarchy)
			{
				base.gameObject.SetActive(true);
				this.amount = 0;
			}
			if (base.transform.localScale.x < 2f)
			{
				base.transform.localScale *= 1.3f;
			}
			this.amount += amount;
			text.text = prefix + this.amount;
			startFadeTime = MyTime.time + timeToFade;
		}
	}

	private void Update()
	{
		base.transform.localScale = Vector3.Lerp(base.transform.localScale, Vector3.one, Time.deltaTime * 6f);
		if (MyTime.time > startFadeTime)
		{
			float num = (MyTime.time - startFadeTime) / timeToFade;
			text.alpha = 1f - Mathf.Clamp01(num);
		}
		else
		{
			text.alpha = 1f;
		}
		if (MyTime.time > startFadeTime + fadeTime)
		{
			base.gameObject.SetActive(false);
		}
	}
}
