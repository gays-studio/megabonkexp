using Assets.Scripts.Utility;
using UnityEngine;

public class Boulder : MonoBehaviour
{
	public Rigidbody rb;

	private float defaultSize = 2f;

	public float frictionStrength = 0.5f;

	public AudioSource audio;

	private float minSpeedVolume = 2f;

	private float maxVolumeSpeed = 20f;

	private void Start()
	{
		float num = base.transform.localScale.x / defaultSize;
		rb.mass *= num;
	}

	private void FixedUpdate()
	{
		if (rb.velocity.sqrMagnitude > 0.001f)
		{
			Vector3 force = -rb.velocity.normalized * frictionStrength * MyTime.fixedDeltaTime * 50f;
			rb.AddForce(force, ForceMode.Force);
		}
		if (rb.angularVelocity.sqrMagnitude > 0.001f)
		{
			Vector3 torque = -rb.angularVelocity.normalized * frictionStrength * 0.2f * MyTime.fixedDeltaTime * 50f;
			rb.AddTorque(torque, ForceMode.Force);
		}
	}

	private void Update()
	{
		if (!MyTime.paused)
		{
			float num = Mathf.Clamp01((rb.velocity.magnitude - minSpeedVolume) / (maxVolumeSpeed - minSpeedVolume));
			audio.volume = num * 0.85f;
			if (audio.volume <= 0f && audio.isPlaying)
			{
				audio.Stop();
			}
			else if (audio.volume > 0f && !audio.isPlaying)
			{
				audio.Play();
			}
		}
	}
}
