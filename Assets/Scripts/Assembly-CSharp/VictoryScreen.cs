using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.Animation;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

public class VictoryScreen : MonoBehaviour
{
	public GameObject content;

	public RawImage background;

	public RawImage itemDisplay;

	public TextMeshProUGUI itemNameText;

	public TextMeshProUGUI extraText;

	public TextMeshProUGUI t_score;

	public ParticleSystem ps;

	public GameObject btnContinue;

	public GameObject coinFx;

	public UiAnimation buttonAnimation;

	private float fadeInTime;

	private float fadeOutTime;

	private float cardDesiredScale;

	private float textDesiredScale;

	private float desiredAlpha;

	private float yRotation;

	public AudioSource silverSfx;

	public AudioSource silverSfxFinish;

	private float animatorTime;

	private float animatorSpeed;

	public AudioSource sfx;

	private bool silverStarted;

	private int maxSilver;

	private float silverTimer;

	private float silverAnimateTime;

	private void Start()
	{
		background.color = GetBackgroundColor();
		background.CrossFadeAlpha(0f, 0f, ignoreTimeScale: true);
		background.CrossFadeAlpha(desiredAlpha, fadeInTime, ignoreTimeScale: false);
		itemNameText.transform.localScale = Vector3.zero;
		btnContinue.gameObject.SetActive(false);
		StartCoroutine(ShowNewItem());
	}

	private void Update()
	{
		Animate();
	}

	private Color GetBackgroundColor()
	{
		return Color.Lerp(MyColorUtility.GetTierColor(MapController.runConfig.mapTierIndex), Color.black, 0.85f);
	}

	private void Animate()
	{
		float t = Mathf.Clamp01(animatorTime * 0.85f);
		float t2 = Mathf.Clamp01(animatorTime * 0.5f);
		float num = Easing.OutElastic(t);
		float num2 = Easing.OutElastic(t2);
		itemDisplay.transform.localScale = Vector3.one * num;
		itemDisplay.transform.localRotation = Quaternion.Euler(0f, 0f, (num2 - 1f) * 10f);
		float t3 = Mathf.Clamp01((animatorTime - 0.1f) * 0.5f);
		yRotation = Mathf.Lerp(yRotation, 0f, Time.deltaTime * 3f);
		float num3 = Easing.OutPower(t3, 20);
		float num4 = Easing.OutElastic(t3);
		itemNameText.transform.localScale = Vector3.one * num3;
		itemNameText.transform.localRotation = Quaternion.Euler(0f, 0f, (num4 - 1f) * 5f);
		if (extraText.gameObject.activeInHierarchy)
		{
			extraText.transform.localScale = Vector3.Lerp(extraText.transform.localScale, Vector3.one, Time.deltaTime * 6f);
		}
		animatorTime += Time.deltaTime * animatorSpeed;
		if (silverStarted && silverTimer < silverAnimateTime)
		{
			silverTimer = Mathf.Clamp(silverTimer + Time.deltaTime, 0f, silverAnimateTime);
			float num5 = silverTimer / silverAnimateTime;
			int num6 = Mathf.RoundToInt(Mathf.Lerp(0f, maxSilver, num5));
			int b = Mathf.FloorToInt(silverTimer / 0.12f);
			num6 = Mathf.Max(num6, b);
			extraText.text = $"<sprite name=silver> {num6}" + "\n<size=60%>Silver Earned";
			silverSfx.pitch = 1f + 0.25f * num5;
			silverSfx.volume = 0.3f + num5 * 0.2f;
			if (silverTimer >= silverAnimateTime || num6 >= maxSilver)
			{
				FinishSilverCounter();
			}
		}
		if (silverTimer > 0f && silverTimer < silverAnimateTime && SaveManager.Instance?.config != null && MyInputManager.GetButtonDown(MyInputManager.Interact))
		{
			FinishSilverCounter();
		}
	}

	private void FinishSilverCounter()
	{
		silverTimer = silverAnimateTime;
		silverSfxFinish.Play();
		silverSfx.Stop();
		extraText.transform.localScale = Vector3.one * 1.6f;
		Invoke("ShowButton", 0.25f);
		coinFx.SetActive(true);
		extraText.text = $"<sprite name=silver> {maxSilver}\n<size=60%>{LocalizationUtility.GetLocalizedString("Game_RoundOver", "VICTORY_SILVER")}";
	}

	private void ShowButton()
	{
		btnContinue.SetActive(true);
		buttonAnimation.CrossFadeAndScaleIn(0.5f, EEasing.InOutCirc);
		ButtonManager.ForceHoverButton(btnContinue.GetComponent<MyButton>());
	}

	private IEnumerator ShowNewItem()
	{
		content.SetActive(true);
		sfx.Play();
		ps.startColor = MyColorUtility.GetTierColor(MapController.runConfig.mapTierIndex);
		ps.Play();
		LocalizedString localizedStringReference = LocalizationUtility.GetLocalizedStringReference("Other", "TIER_SMART");
		Dictionary<string, string> dictionary = new Dictionary<string, string> { 
		{
			"tier",
			(MapController.runConfig.mapTierIndex + 1).ToString()
		} };
		string localizedString = localizedStringReference.GetLocalizedString(new object[1] { dictionary });
		t_score.color = MyColorUtility.GetTierColor(MapController.runConfig.mapTierIndex);
		t_score.text = localizedString + "\n<size=50%>" + LocalizationUtility.GetLocalizedString("Game_RoundOver", "VICTORY_COMPLETED");
		extraText.text = "";
		animatorTime = 0f;
		yRotation = 720f;
		yield return new WaitForSeconds(1f);
		maxSilver = RunStats.GetStat(EMyStat.silverEarned);
		extraText.transform.localScale = Vector3.zero;
		extraText.gameObject.SetActive(true);
		silverStarted = true;
		silverSfx.Play();
	}

	public VictoryScreen()
	{
		fadeInTime = 0.6f;
		fadeOutTime = 0.2f;
		desiredAlpha = 0.99f;
		yRotation = 1000f;
		animatorSpeed = 0.8f;
		silverAnimateTime = 1.75f;
	}
}
