using System.Collections.Generic;
using UnityEngine;

public class SkatingAnimations : MonoBehaviour
{
	public Animator animator;

	private PlayerMovement playerMovement;

	public AudioSource skateSfx;

	private string lastAnimationName;

	private float maxVolume = 0.15f;

	private float skateVolumeBoost = 1f;

	private float idleThreshold = 1f;

	private Queue<float> speedChangeQueue = new Queue<float>();

	private Queue<float> rotationChangeQueue = new Queue<float>();

	private float previousSpeed;

	private Vector3 previousForward;

	private int averageFrameCount = 10;

	private float speedChangeThreshold = 0.06f;

	private float rotationChangeThreshold = 2f;

	private float nextKickTime;

	private float minKickInterval = 0.5f;

	private float maxKickInterval = 1.5f;

	private void Awake()
	{
		playerMovement = base.transform.root.GetComponent<PlayerMovement>();
	}

	private void Update()
	{
		if (playerMovement == null)
		{
			return;
		}
		bool num = playerMovement.IsTouchingGround();
		float magnitude = playerMovement.GetVelocity().magnitude;
		if (num && magnitude > idleThreshold)
		{
			if (!skateSfx.isPlaying)
			{
				skateSfx.volume = 0f;
				skateSfx.Play();
			}
			float num2 = maxVolume;
			if (magnitude < 15f)
			{
				num2 *= (magnitude - 1f) / 15f;
			}
			skateSfx.volume = Mathf.Lerp(skateSfx.volume, num2 * skateVolumeBoost, Time.deltaTime * 15f);
		}
		else if (skateSfx.isPlaying)
		{
			skateSfx.volume = Mathf.Lerp(skateSfx.volume, 0f, Time.deltaTime * 15f);
			if (skateSfx.volume <= 0.005f)
			{
				skateSfx.Stop();
			}
		}
		skateVolumeBoost = Mathf.Lerp(skateVolumeBoost, 1f, Time.deltaTime * 8f);
	}

	public void Kick()
	{
		skateVolumeBoost = 3f;
	}

	private void FixedUpdate()
	{
		if (playerMovement == null)
		{
			return;
		}
		Rigidbody rb = playerMovement.GetRb();
		float magnitude = rb.velocity.magnitude;
		float item = magnitude - previousSpeed;
		speedChangeQueue.Enqueue(item);
		if (speedChangeQueue.Count > averageFrameCount)
		{
			speedChangeQueue.Dequeue();
		}
		float num = 0f;
		foreach (float item2 in speedChangeQueue)
		{
			num += item2;
		}
		float num2 = num / (float)speedChangeQueue.Count;
		bool flag = num2 > speedChangeThreshold;
		if (num2 > -0.02f && Physics.Raycast(base.transform.position + Vector3.up, Vector3.down, out var hitInfo, 1.5f, GameManager.Instance.whatIsGround))
		{
			Vector3 velocity = rb.velocity;
			float num3 = Vector3.Angle(Vector3.up, hitInfo.normal);
			flag = flag || (num3 > 5f && velocity.y > 1f);
		}
		previousSpeed = magnitude;
		Vector3 forward = base.transform.forward;
		float item3 = Vector3.Angle(previousForward, forward);
		rotationChangeQueue.Enqueue(item3);
		if (rotationChangeQueue.Count > averageFrameCount)
		{
			rotationChangeQueue.Dequeue();
		}
		float num4 = 0f;
		foreach (float item4 in rotationChangeQueue)
		{
			num4 += item4;
		}
		bool flag2 = num4 / (float)rotationChangeQueue.Count > rotationChangeThreshold || flag;
		previousForward = forward;
		if (Time.time >= nextKickTime && playerMovement.GetWishDir() != Vector3.zero)
		{
			nextKickTime = Time.time + UnityEngine.Random.Range(minKickInterval, maxKickInterval);
			flag2 = true;
		}
		bool value = playerMovement.GetWishDir() == Vector3.zero && rb.velocity.magnitude < idleThreshold;
		animator.SetBool("idle", value);
		animator.SetBool("kicking", flag2);
	}
}
