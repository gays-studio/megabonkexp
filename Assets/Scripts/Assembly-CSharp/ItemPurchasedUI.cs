using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.UI.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

public class ItemPurchasedUI : MonoBehaviour
{
	public GameObject content;

	public RawImage background;

	public RawImage itemDisplay;

	public TextMeshProUGUI itemNameText;

	public TextMeshProUGUI extraText;

	public ParticleSystem ps;

	private bool hasClaimedAchievement;

	private float fadeInTime = 0.6f;

	private float fadeOutTime = 0.2f;

	private float cardDesiredScale;

	private float textDesiredScale;

	private float desiredAlpha = 0.99f;

	private float yRotation = 1000f;

	private float animatorTime;

	private float animatorSpeed = 0.8f;

	public AudioSource sfx;

	public Texture silverIcon;

	private void Awake()
	{
		UnlocksFooter.A_Purchased = (Action<UnlockableBase>)Delegate.Combine(UnlocksFooter.A_Purchased, new Action<UnlockableBase>(OnItemPurchased));
		ProgressionSaveFile.A_AchievementClaimed = (Action<MyAchievement>)Delegate.Combine(ProgressionSaveFile.A_AchievementClaimed, new Action<MyAchievement>(OnAchievementClaimed));
		SkinContainer.A_Purchased = (Action<SkinData>)Delegate.Combine(SkinContainer.A_Purchased, new Action<SkinData>(OnSkinPurchased));
	}

	private void OnDestroy()
	{
		UnlocksFooter.A_Purchased = (Action<UnlockableBase>)Delegate.Remove(UnlocksFooter.A_Purchased, new Action<UnlockableBase>(OnItemPurchased));
		ProgressionSaveFile.A_AchievementClaimed = (Action<MyAchievement>)Delegate.Remove(ProgressionSaveFile.A_AchievementClaimed, new Action<MyAchievement>(OnAchievementClaimed));
		SkinContainer.A_Purchased = (Action<SkinData>)Delegate.Remove(SkinContainer.A_Purchased, new Action<SkinData>(OnSkinPurchased));
	}

	private void OnSkinPurchased(SkinData skinData)
	{
		StartCoroutine(ShowNewItem(skinData));
	}

	private void OnItemPurchased(UnlockableBase unlockable)
	{
		StartCoroutine(ShowNewItem(unlockable));
	}

	private void OnAchievementClaimed(MyAchievement achievement)
	{
	}

	private void Update()
	{
		Animate();
	}

	private void Test()
	{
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

	private IEnumerator ShowNewItem(UnlockableBase unlockable)
	{
		yield return new WaitForSeconds(0.1f);
		content.SetActive(value: true);
		sfx.Play();
		ps.Play();
		background.CrossFadeAlpha(0f, 0f, ignoreTimeScale: true);
		background.CrossFadeAlpha(desiredAlpha, fadeInTime, ignoreTimeScale: false);
		itemDisplay.texture = unlockable.GetIcon();
		itemNameText.text = unlockable.GetName();
		itemNameText.transform.localScale = Vector3.zero;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("item", unlockable.GetUnlockableTypeDisplayString());
		extraText.text = LocalizationUtility.GetLocalizedStringReference("MainMenuOther", "ITEM_PURCHASED").GetLocalizedString(dictionary) + " <size=130%><sprite name=\"Check\" color=#04ff00>";
		yRotation = 720f;
		animatorTime = 0f;
	}

	private IEnumerator ShowNewItem(MyAchievement achievement)
	{
		yield return new WaitForSeconds(0.1f);
		content.SetActive(value: true);
		sfx.Play();
		ps.Play();
		background.CrossFadeAlpha(0f, 0f, ignoreTimeScale: true);
		background.CrossFadeAlpha(desiredAlpha, fadeInTime, ignoreTimeScale: false);
		itemDisplay.texture = silverIcon;
		itemNameText.text = achievement.GetRewardString() ?? "";
		itemNameText.transform.localScale = Vector3.zero;
		extraText.text = LocalizationUtility.GetLocalizedStringReference("MainMenuOther", "JUICE").GetLocalizedString() + " <size=130%><sprite name=\"Check\" color=#04ff00>";
		yRotation = 720f;
		animatorTime = 0f;
	}

	public void Close()
	{
		StopAllCoroutines();
		content.SetActive(value: false);
		ps.Stop();
	}
}
