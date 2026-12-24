using Assets.Scripts.Utility;
using MilkShake;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class ShrineSpawnAnimation : MonoBehaviour
{
	public float offset;

	private float moveOverTime = 3f;

	public ShakePreset shakePreset;

	private Vector3 fromPos;

	private Vector3 toPos;

	private bool started;

	private float timer;

	public void Activate()
	{
		started = true;
		base.gameObject.SetActive(value: true);
		base.transform.position += Vector3.down * offset;
		fromPos = base.transform.position;
		toPos = base.transform.position + Vector3.up * offset;
		PlayerCamera.Instance.shaker.Shake(shakePreset);
	}

	private void FixedUpdate()
	{
		if (started && timer < moveOverTime)
		{
			timer = Mathf.Min(moveOverTime, timer + MyTime.fixedDeltaTime);
			float t = timer / moveOverTime;
			base.transform.position = Vector3.Lerp(fromPos, toPos, Easing.OutCirc(t));
		}
	}
}
