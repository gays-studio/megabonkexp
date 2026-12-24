using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeWorldUi : MonoBehaviour
{
	public MaskableGraphic damageText;

	public MaskableGraphic otherText;

	private Vector3 randomDir;

	public CanvasGroup cGroup;

	private Vector3 defaultScale;

	private float fadeTime = 0.6f;

	public float startFadeoutTime = 0.5f;

	private bool started;

	private IEnumerator shakeRoutine;

	private float moveMultiplier = 1f;

	private float speed = 8f;

	private Vector3 moveDir;

	private float desiredScale = 4f;

	private void StartFadeOut()
	{
		damageText.CrossFadeAlpha(0f, fadeTime, ignoreTimeScale: true);
		otherText.CrossFadeAlpha(0f, fadeTime, ignoreTimeScale: true);
	}

	public void Start()
	{
		damageText.CrossFadeAlpha(1f, 0f, ignoreTimeScale: true);
		otherText.CrossFadeAlpha(1f, 0f, ignoreTimeScale: true);
		base.gameObject.SetActive(value: true);
		speed = 8f;
		desiredScale = 4f;
		if (defaultScale == Vector3.zero)
		{
			defaultScale = base.transform.localScale;
		}
		base.transform.localScale = defaultScale * 0.1f;
		_ = PlayerCamera.Instance.transform.position;
		_ = base.transform.position;
		randomDir = UnityEngine.Random.insideUnitSphere;
		moveDir = Vector3.up + (randomDir + base.transform.forward) * moveMultiplier;
		Invoke("StartFadeOut", startFadeoutTime);
		Invoke("DestroySelf", startFadeoutTime + fadeTime);
		started = true;
	}

	private void Update()
	{
		if (started)
		{
			base.transform.position += moveDir * Time.deltaTime * speed;
			speed = Mathf.Lerp(speed, 0.02f, Time.deltaTime * 6f);
			base.transform.localScale = Vector3.Lerp(base.transform.localScale, defaultScale * desiredScale, Time.deltaTime * 10f);
			desiredScale = Mathf.Lerp(desiredScale, 3f, Time.deltaTime * 3f);
		}
	}

	private void DestroySelf()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
