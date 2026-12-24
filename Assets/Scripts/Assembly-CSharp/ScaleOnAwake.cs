using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class ScaleOnAwake : MonoBehaviour
{
	private Vector3 defaultScale;

	public float scaleTime;

	private float t;

	private void OnEnable()
	{
		if (defaultScale == Vector3.zero)
		{
			FindScale();
		}
		base.transform.localScale = Vector3.zero;
		t = 0f;
	}

	private void FindScale()
	{
		defaultScale = base.transform.localScale;
	}

	private void Update()
	{
		if (!(t >= 1f))
		{
			t += Time.deltaTime / scaleTime;
			base.transform.localScale = Vector3.Lerp(base.transform.localScale, defaultScale, Easing.InOutCirc(Mathf.Clamp01(t)));
		}
	}

	public ScaleOnAwake()
	{
		scaleTime = 0.5f;
	}
}
