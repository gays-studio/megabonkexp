using Assets.Scripts.Utility;
using UnityEngine;

public class ObjectAnimation : MonoBehaviour
{
	public float scale = 0.2f;

	public float scaleSpeed = 2f;

	private Vector3 defaultScale;

	private void Awake()
	{
		defaultScale = base.transform.localScale;
	}

	private void Update()
	{
		float num = 1f + (Mathf.PingPong(MyTime.time * scaleSpeed, scale) - scale * 0.5f);
		base.transform.localScale = Vector3.Lerp(base.transform.localScale, defaultScale * num, MyTime.deltaTime * 10f);
	}
}
