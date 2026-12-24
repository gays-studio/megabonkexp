using MilkShake;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class GraveyardBossMetalGate : MonoBehaviour
{
	public Transform uiArrowTarget;

	public AudioSource sfxOpen;

	public ShakePreset shakePreset;

	private bool isOpen;

	private float timer;

	private float moveOverTime = 2f;

	private Vector3 startPos;

	private Vector3 endPos;

	public void Open()
	{
		if (!isOpen)
		{
			isOpen = true;
			UiManager.Instance.objectiveArrow.SetTarget(uiArrowTarget, Vector3.up * 4f, 6f, 60f);
			startPos = base.transform.position;
			endPos = startPos + Vector3.up * 12f;
			sfxOpen.Play();
			PlayerCamera.Instance.shaker.Shake(shakePreset);
		}
	}

	private void Update()
	{
		if (isOpen && timer < moveOverTime)
		{
			timer += Time.deltaTime;
			float t = Easing.InOutQuad(Mathf.Clamp01(timer / moveOverTime));
			base.transform.position = Vector3.Lerp(startPos, endPos, t);
		}
	}
}
