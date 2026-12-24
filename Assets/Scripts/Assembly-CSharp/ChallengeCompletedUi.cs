using System;
using System.Collections;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

public class ChallengeCompletedUi : MonoBehaviour
{
	public AudioSource sfx;

	public GameObject content;

	public GameObject text;

	public GameObject challengeBox;

	public TextMeshProUGUI t_header;

	public TextMeshProUGUI t_description;

	public TextSizer textSizer;

	public CanvasGroup canvasGroup;

	public GameObject particles;

	public RawImage shadow;

	private float fadeInTime = 0.6f;

	private float fadeOutTime = 0.2f;

	private float cardDesiredScale;

	private float textDesiredScale;

	private float desiredAlpha = 0.98f;

	private float animatorTime;

	private float animatorSpeed = 0.8f;

	public Image background;

	private void Awake()
	{
		ChallengesTracker.A_ChallengeCompleted = (Action<ChallengeData>)Delegate.Combine(ChallengesTracker.A_ChallengeCompleted, new Action<ChallengeData>(OnAchievementUnlocked));
	}

	private void OnDestroy()
	{
		ChallengesTracker.A_ChallengeCompleted = (Action<ChallengeData>)Delegate.Remove(ChallengesTracker.A_ChallengeCompleted, new Action<ChallengeData>(OnAchievementUnlocked));
	}

	private void Test()
	{
	}

	private void OnAchievementUnlocked(ChallengeData challenge)
	{
		t_header.text = challenge.GetDisplayName();
		StartCoroutine(StartAnimate());
	}

	private void Update()
	{
		Animate();
	}

	private void Animate()
	{
		if (!content.activeSelf)
		{
			return;
		}
		float t = Mathf.Clamp01((animatorTime - 0.1f) * 0.5f);
		float num = Easing.OutPower(t, 20);
		float num2 = Easing.OutElastic(t);
		text.transform.localScale = Vector3.one * num;
		text.transform.localRotation = Quaternion.Euler(0f, 0f, (num2 - 1f) * 5f);
		float t2 = Mathf.Clamp01(animatorTime - 0.5f);
		float num3 = Easing.OutPower(t2, 10);
		challengeBox.transform.localScale = Vector3.one * num3;
		animatorTime += MyTime.deltaTime * animatorSpeed;
		if (animatorTime > 1.5f)
		{
			animatorSpeed = -0.8f;
		}
		if (animatorSpeed < 0f && animatorTime < 0.55f)
		{
			background.CrossFadeAlpha(0f, 0.3f, ignoreTimeScale: false);
		}
		if (animatorTime < 0f)
		{
			animatorTime = 0f;
			content.SetActive(value: false);
			particles.gameObject.SetActive(value: false);
		}
	}

	private IEnumerator StartAnimate()
	{
		while (!Application.isFocused)
		{
			yield return new WaitForSeconds(MyTime.deltaTime);
		}
		content.SetActive(value: true);
		canvasGroup.alpha = 1f;
		background.CrossFadeAlpha(0f, 0f, ignoreTimeScale: true);
		background.CrossFadeAlpha(desiredAlpha, fadeInTime, ignoreTimeScale: false);
		sfx.Play();
		text.transform.localScale = Vector3.zero;
		challengeBox.transform.localScale = Vector3.zero;
		animatorTime = 0f;
		animatorSpeed = 0.8f;
		particles.gameObject.SetActive(value: true);
	}
}
