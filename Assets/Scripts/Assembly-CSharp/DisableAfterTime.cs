using Assets.Scripts.Utility;
using UnityEngine;

public class DisableAfterTime : MonoBehaviour
{
	public float disableDelay = 1.5f;

	private float disableAtTime;

	private void OnEnable()
	{
		disableAtTime = MyTime.time + disableDelay;
	}

	private void Update()
	{
		if (MyTime.time > disableAtTime)
		{
			base.gameObject.SetActive(value: false);
		}
	}
}
