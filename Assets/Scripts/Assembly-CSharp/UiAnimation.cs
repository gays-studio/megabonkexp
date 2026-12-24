using Assets.Scripts.UI.Animation;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

public class UiAnimation : MonoBehaviour
{
	public MaskableGraphic element;

	private MaskableGraphic[] subElements;

	private bool checkedChildren;

	private float scaleTarget;

	private float scaleTimer;

	private float scaleTimespan;

	private float fromScale;

	private EEasing scaleEasing;

	private void Awake()
	{
		subElements = GetComponentsInChildren<MaskableGraphic>();
	}

	private void CheckSubElements()
	{
		if (!checkedChildren)
		{
			checkedChildren = true;
			subElements = GetComponentsInChildren<MaskableGraphic>();
		}
	}

	public void CrossFadeAndScaleIn(float time, EEasing easing = EEasing.Linear)
	{
		CheckSubElements();
		CrossFade(0f, 0f);
		CrossFade(1f, time);
		Scale(0f, 0f, easing);
		Scale(1f, time, easing);
	}

	public void ScaleIn(float time, EEasing easing = EEasing.Linear)
	{
		CheckSubElements();
		Scale(0f, 0f, easing);
		Scale(1f, time, easing);
	}

	public void CrossFade(float alpha, float time)
	{
		CheckSubElements();
		MaskableGraphic[] array = subElements;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].CrossFadeAlpha(alpha, time, ignoreTimeScale: true);
		}
	}

	public void Scale(float scale, float time, EEasing easing = EEasing.Linear)
	{
		CheckSubElements();
		fromScale = element.transform.localScale.x;
		scaleTarget = scale;
		scaleTimer = 0f;
		scaleTimespan = time;
		scaleEasing = easing;
		if (time == 0f)
		{
			scaleTimer = 1f;
			element.transform.localScale = Vector3.one * scale;
		}
	}

	private void Update()
	{
		if (scaleTimer < 1f)
		{
			scaleTimer = Mathf.Clamp01(scaleTimer + Time.deltaTime / scaleTimespan);
			element.transform.localScale = Vector3.Lerp(Vector3.one * fromScale, Vector3.one * scaleTarget, GetEaseValue(scaleTimer, scaleEasing));
		}
	}

	private float GetEaseValue(float value, EEasing easing)
	{
		if (easing == EEasing.OutCirc)
		{
			return Easing.OutCirc(value);
		}
		if (easing == EEasing.InOutCirc)
		{
			return Easing.InOutCirc(value);
		}
		return value;
	}
}
