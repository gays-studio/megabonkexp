using System;
using Assets.Scripts.Utility;
using UnityEngine;

public class SmokeAndShakeObject : MonoBehaviour
{
	[Range(0.5f, 3f)]
	public float shakeStrength = 1f;

	private float readyAtTime;

	private float maxDistanceToPlayer = 6400f;

	private float minSpeed = 10f;

	private float maxSpeed = 40f;

	public static Action<float> A_Impact;

	private void OnCollisionEnter(Collision other)
	{
		if (other.gameObject.layer != LayerMask.NameToLayer("Player") && !(MyTime.time < readyAtTime) && !(other.relativeVelocity.magnitude < minSpeed))
		{
			Quaternion rotation = Quaternion.LookRotation(other.contacts[0].normal);
			Vector3 point = other.contacts[0].point;
			UnityEngine.Object.Instantiate(EffectManager.Instance.smokeHit, point, rotation);
			readyAtTime = MyTime.time + 0.5f;
		}
	}
}
