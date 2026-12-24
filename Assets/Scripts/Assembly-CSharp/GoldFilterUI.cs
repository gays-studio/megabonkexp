using System;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

public class GoldFilterUI : MonoBehaviour
{
	public CanvasGroup canvas;

	public RawImage goldenUi;

	public Transform lines1;

	public Transform lines2;

	private float timeLeft;

	private void Awake()
	{
		Pickup.A_PickupTriggered = (Action<Pickup>)Delegate.Combine(Pickup.A_PickupTriggered, new Action<Pickup>(OnPickup));
	}

	private void OnDestroy()
	{
		Pickup.A_PickupTriggered = (Action<Pickup>)Delegate.Remove(Pickup.A_PickupTriggered, new Action<Pickup>(OnPickup));
	}

	private void OnPickup(Pickup pickup)
	{
		if (pickup.ePickup == EPickup.Stonks)
		{
			timeLeft = PowerupConstants.GetStonksTime();
		}
	}

	private void Update()
	{
		if (timeLeft > 0f)
		{
			timeLeft = Mathf.Max(timeLeft - MyTime.deltaTime, 0f);
			if (timeLeft <= 1f)
			{
				canvas.alpha = Mathf.Lerp(1f, 0f, 1f - timeLeft);
			}
			else
			{
				canvas.alpha = Mathf.Lerp(canvas.alpha, 1f, MyTime.deltaTime * 5f);
			}
			Color color = goldenUi.color;
			color.a = Mathf.PingPong(MyTime.time * 0.25f, 0.1f) + 0.15f;
			goldenUi.color = color;
			float t = Easing.InOutQuad(0.1f * MyTime.time % 1f);
			lines1.transform.Rotate(Vector3.forward, MyTime.deltaTime * 20f);
			lines2.transform.Rotate(Vector3.forward, MyTime.deltaTime * -20f);
			float num = Mathf.Lerp(lines1.transform.localScale.x, Mathf.PingPong(MyTime.time, 0.5f) + 2f, t);
			lines1.transform.localScale = Vector3.one * num;
		}
	}
}
