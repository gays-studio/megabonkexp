using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using UnityEngine;

public class HoverAnimations : MonoBehaviour
{
	public Transform player;

	public AudioSource audioHoverLoop;

	public AudioSource audioSpin;

	public Animator animator;

	private Vector3 defaultPos;

	private Vector3 defaultRotation;

	private float currentPitch;

	private float nextLandingReadyTime;

	private float landingInterval = 0.25f;

	private float minLandingSpeed = 4f;

	private float maxLandingSpeed = 20f;

	public float sinSpeed = 5f;

	public float height = 0.5f;

	private float currentLandingOffset;

	private float landingOffset;

	private float minLandingOffset = 1f;

	private float maxLandingOffset = 2.3f;

	public float landingResetSpeed = 5f;

	public float landingSpeed = 8f;

	private float lastVelY;

	private float currentLean;

	private float targetLean;

	public float maxLeanAngle = 25f;

	public float leanSpeed = 5f;

	public float maxSpeedForLean = 40f;

	private float newLean;

	private void Start()
	{
		defaultPos = player.localPosition;
		defaultRotation = player.localRotation.eulerAngles;
	}

	private void Update()
	{
		if (MyPlayer.Instance == null)
		{
			return;
		}
		float num = Mathf.Clamp01(MyPlayer.Instance.playerMovement.GetSpeedHorizontal() / 60f);
		float b = 1f + Mathf.Max(0f, num) * 6f;
		currentPitch = Mathf.Lerp(currentPitch, b, MyTime.deltaTime * 2f);
		audioHoverLoop.pitch = currentPitch + Mathf.PingPong(MyTime.time * 0.6f, 0.15f);
		float b2 = 0f;
		if (!MyPlayer.Instance.playerMovement.grounded && !MyPlayer.Instance.playerMovement.IsCrouching())
		{
			b2 = 0.09f;
		}
		audioSpin.volume = Mathf.Lerp(audioSpin.volume, b2, MyTime.deltaTime * 7f);
	}

	private void OnLanded(float speed)
	{
		if (MyTime.time < nextLandingReadyTime)
		{
			return;
		}
		nextLandingReadyTime = MyTime.time + landingInterval;
		if (!(speed < minLandingSpeed))
		{
			float num = Mathf.Clamp01((speed - minLandingSpeed) / (maxLandingSpeed - minLandingSpeed));
			landingOffset = Mathf.Lerp(minLandingOffset, maxLandingOffset, num);
			currentPitch -= Mathf.Max(num * 0.5f, 0.2f);
		}
	}

	private void LateUpdate()
	{
		float num = (Mathf.Sin(MyTime.time * sinSpeed) * 0.5f + 0.5f) * height;
		player.transform.localPosition = defaultPos + Vector3.up * num + Vector3.down * currentLandingOffset;
		landingOffset = Mathf.Lerp(landingOffset, 0f, MyTime.deltaTime * landingResetSpeed);
		currentLandingOffset = Mathf.Lerp(currentLandingOffset, landingOffset, MyTime.deltaTime * landingSpeed);
		LeanRotation();
	}

	private void LeanRotation()
	{
		if (MyPlayer.Instance == null)
		{
			return;
		}
		Vector3 velocity = MyPlayer.Instance.playerMovement.GetVelocity();
		velocity.y = 0f;
		float magnitude = velocity.magnitude;
		if (magnitude >= 0.01f)
		{
			float x = player.InverseTransformDirection(velocity.normalized).x;
			float num = Mathf.Clamp01(magnitude / maxSpeedForLean);
			targetLean = x * maxLeanAngle * num;
		}
		else
		{
			targetLean = 0f;
		}
		currentLean = Mathf.Lerp(currentLean, targetLean, MyTime.deltaTime * leanSpeed);
		player.localRotation = Quaternion.Euler(defaultRotation.x, defaultRotation.y, defaultRotation.z + currentLean);
	}

	private void FixedUpdate()
	{
		if (!(MyPlayer.Instance == null))
		{
			float num = MyPlayer.Instance.playerMovement.GetVelocity().y - lastVelY;
			if (num > minLandingSpeed || num < 0f - minLandingSpeed)
			{
				OnLanded(num);
			}
			lastVelY = MyPlayer.Instance.playerMovement.GetVelocity().y;
		}
	}
}
