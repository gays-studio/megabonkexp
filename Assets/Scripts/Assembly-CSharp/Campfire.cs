using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class Campfire : MonoBehaviour
{
	public ParticleSystem createFx;

	public AudioSource audioSource;

	public RandomSfx randomSfx;

	private float animationTimer;

	private bool isActive;

	private float animateTime = 0.2f;

	private Vector3 fromScale;

	public void StartFire(Vector3 pos)
	{
		if (createFx.transform.parent != null)
		{
			createFx.transform.SetParent(null);
		}
		base.gameObject.SetActive(true);
		base.transform.position = pos;
		createFx.transform.position = pos + Vector3.up * 0.1f;
		createFx.gameObject.SetActive(true);
		createFx.Play();
		audioSource.enabled = true;
		randomSfx.Play();
		isActive = true;
		fromScale = Vector3.zero;
	}

	public void EndFire()
	{
		isActive = false;
	}

	private void Update()
	{
		animationTimer = Mathf.Clamp(animationTimer + (isActive ? Time.deltaTime : (0f - Time.deltaTime)), 0f, animateTime);
		float t = Easing.InOutCirc(animationTimer / animateTime);
		base.transform.localScale = Vector3.Lerp(fromScale, Vector3.one * 1.5f, t);
		if (animationTimer <= 0f)
		{
			base.gameObject.SetActive(false);
			createFx.gameObject.SetActive(false);
		}
	}
}
