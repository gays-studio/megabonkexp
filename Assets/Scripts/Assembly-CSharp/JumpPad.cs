using Assets.Scripts.Actors.Player;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class JumpPad : MonoBehaviour
{
	public float force = 35f;

	public Transform spring;

	public Transform direction;

	private float animationTime = -1f;

	private float animationScale = 5f;

	private float animationSpeed = 5f;

	public AudioSource audioSource;

	private Vector3 defaultScale;

	private void Awake()
	{
		if (spring != null)
		{
			defaultScale = spring.localScale;
		}
	}

	public Vector3 GetForce()
	{
		if (direction == null)
		{
			return Vector3.up * force;
		}
		return direction.forward * force;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!(other.gameObject != MyPlayer.Instance.gameObject))
		{
			MyPlayer.Instance.playerMovement.JumpPad(this);
			AnimateSpring();
		}
	}

	private void AnimateSpring()
	{
		if (audioSource != null)
		{
			audioSource.Play();
		}
		animationTime = 0f;
	}

	private void Update()
	{
		if (!(animationTime < 0f) && !(animationTime >= 1f) && !(spring == null))
		{
			animationTime += Time.deltaTime * animationSpeed;
			if (animationTime > 1f)
			{
				animationTime = 1f;
				spring.localScale = defaultScale;
				return;
			}
			float t = ((animationTime <= 0.5f) ? (animationTime * 2f) : (2f - animationTime * 2f));
			float num = Easing.InOutCubic(t) * animationScale;
			Vector3 b = new Vector3(defaultScale.x, defaultScale.y + num, defaultScale.z);
			spring.localScale = Vector3.Lerp(spring.localScale, b, num);
		}
	}
}
