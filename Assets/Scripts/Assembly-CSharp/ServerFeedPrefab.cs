using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ServerFeedPrefab : MonoBehaviour
{
	public CanvasGroup canvasGroup;

	public RawImage i_icon;

	public TextMeshProUGUI t_info;

	private float currentTime;

	private float fadeTime = 0.5f;

	private float startFadeTime = 8.5f;

	private float destroyTime;

	private Action<ServerFeedPrefab> timeoutAction;

	public void SetFeed(string f, float duration, Action<ServerFeedPrefab> timeoutAction, Texture icon = null)
	{
		this.timeoutAction = timeoutAction;
		t_info.gameObject.SetActive(value: true);
		t_info.text = f;
		if (icon == null)
		{
			i_icon.enabled = false;
		}
		else
		{
			i_icon.enabled = true;
			i_icon.texture = icon;
		}
		currentTime = 0f;
		startFadeTime = duration;
		StartCoroutine(Show());
	}

	private IEnumerator Show()
	{
		float timer = 0f;
		canvasGroup.alpha = 0f;
		while (timer < 1f)
		{
			timer += Time.deltaTime * 2f;
			canvasGroup.alpha = Mathf.Lerp(0f, 1f, timer);
			yield return null;
		}
		yield return new WaitForSeconds(startFadeTime);
		timer = 0f;
		canvasGroup.alpha = 1f;
		while (timer < 1f)
		{
			timer += Time.deltaTime * 2f;
			canvasGroup.alpha = Mathf.Lerp(1f, 0f, timer);
			yield return null;
		}
		timeoutAction?.Invoke(this);
	}
}
