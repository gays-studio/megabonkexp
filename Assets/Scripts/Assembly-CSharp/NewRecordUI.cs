using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.UI.Animation;
using Assets.Scripts.UI.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

public class NewRecordUI : MonoBehaviour
{
	public GameObject content;

	public RawImage background;

	public RawImage itemDisplay;

	public TextMeshProUGUI itemNameText;

	public TextMeshProUGUI extraText;

	public TextMeshProUGUI t_score;

	public ParticleSystem ps;

	public UiAnimation buttonAnimation;

	private float fadeInTime = 0.6f;

	private float fadeOutTime = 0.2f;

	private float cardDesiredScale;

	private float textDesiredScale;

	private float desiredAlpha = 0.99f;

	private float yRotation = 1000f;

	private float animatorTime;

	private float animatorSpeed = 0.8f;

	public AudioSource sfx;

	private void Start()
	{
		background.CrossFadeAlpha(0f, 0f, ignoreTimeScale: true);
		background.CrossFadeAlpha(desiredAlpha, fadeInTime, ignoreTimeScale: false);
		itemNameText.transform.localScale = Vector3.zero;
		buttonAnimation.CrossFadeAndScaleIn(1f, EEasing.InOutCirc);
		StartCoroutine(ShowNewItem());
	}

	private void Update()
	{
		Animate();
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
		float t4 = Mathf.Clamp01(animatorTime - 0.5f);
		float num5 = Easing.OutPower(t4, 10);
		extraText.transform.localScale = Vector3.one * num5;
		animatorTime += Time.deltaTime * animatorSpeed;
	}

	private IEnumerator ShowNewItem()
	{
		content.SetActive(value: true);
		sfx.Play();
		ps.Play();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("", $"{RunStats.GetStat(EMyStat.kills):N0}");
		string localizedString = LocalizationUtility.GetLocalizedString("Game_RoundOver", "RECORD_NEW", dictionary);
		t_score.text = "<size=115%><sprite name=skull></size> " + localizedString;
		extraText.text = "";
		int newRecordRank = UiManager.Instance.deathScreen.newRecordRank;
		string newRecordLbName = UiManager.Instance.deathScreen.newRecordLbName;
		SteamLeaderboardNew leaderboard = SteamLeaderboardsManagerNew.GetLeaderboard(newRecordLbName);
		int num = leaderboard?.GetTotalEntries(newRecordLbName) ?? (newRecordRank + 1);
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		dictionary2.Add("rank", $"{newRecordRank:N0}");
		string localizedString2 = LocalizationUtility.GetLocalizedString("Game_RoundOver", "RECORD_RANKING", dictionary2);
		Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
		float num2 = (float)newRecordRank / (float)num * 100f;
		dictionary3.Add("percentile", $"{num2:F1}");
		string localizedString3 = LocalizationUtility.GetLocalizedString("Game_RoundOver", "RECORD_PERCENTILE", dictionary3);
		extraText.text = localizedString2 + "<size=75%>\n" + localizedString3;
		yRotation = 720f;
		animatorTime = 0f;
		yield break;
	}
}
