using MilkShake;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class DungeonPressurePlate : MonoBehaviour
{
	private bool opened;

	public GameObject blocker;

	public AudioSource sfxPlate;

	public AudioSource sfxBlocker;

	public ShakePreset shakePreset;

	private Vector3 startPos;

	private Vector3 endPos;

	private float progressTimer;

	private float progressDuration = 0.55f;

	private void OnTriggerEnter(Collider other)
	{
		if (!opened && other.gameObject.layer == LayerMask.NameToLayer("Player"))
		{
			Move();
		}
	}

	private void Move()
	{
		opened = true;
		startPos = base.transform.position;
		endPos = startPos + Vector3.down * 0.25f;
		sfxPlate.Play();
	}

	private void FinishMove()
	{
		sfxBlocker.Play();
		PlayerCamera.Instance.shaker.Shake(shakePreset);
		blocker.gameObject.transform.position += blocker.transform.up * 5.5f;
	}

	private void Update()
	{
		if (opened && !(progressTimer >= 1f))
		{
			progressTimer = Mathf.Clamp01(progressTimer + Time.deltaTime / progressDuration);
			base.transform.position = Vector3.Lerp(startPos, endPos, Easing.InOutQuad(progressTimer));
			if (progressTimer >= 1f)
			{
				FinishMove();
			}
		}
	}
}
