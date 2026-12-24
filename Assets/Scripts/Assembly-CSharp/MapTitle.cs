using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements.Experimental;

public class MapTitle : MonoBehaviour
{
	private float delay = 0.5f;

	private float visibleTime = 2f;

	private float fadeTime = 2f;

	public TextMeshProUGUI t_title;

	public TextMeshProUGUI t_description;

	public TextMeshProUGUI t_tier;

	public CanvasGroup titleCanvasGroup;

	private float alphaTimer;

	public StageData testStage;

	public LocalizedString cryptTitle;

	public LocalizedString cryptDesc;

	private bool started;

	private RunConfig runConfig;

	private int numTimesShowed;

	private float totalTimer;

	private bool hasPlayedSfx;

	private bool isFading;

	private bool isTyping;

	private int numDescriptionsShowed;

	public AudioSource textSfx;

	public RandomSfx letterSfx;

	private bool done;

	public void StartAnimation()
	{
		if (MapController.IsFinalBossStage())
		{
			return;
		}
		base.gameObject.SetActive(value: true);
		started = true;
		done = false;
		alphaTimer = 0f;
		totalTimer = 0f;
		hasPlayedSfx = false;
		isFading = false;
		isTyping = false;
		t_description.text = string.Empty;
		runConfig = MapController.runConfig;
		if (runConfig != null)
		{
			if (MapController.currentMap.eMap == EMap.Graveyard)
			{
				SetGraveyardText();
			}
			else
			{
				SetMapText();
			}
			titleCanvasGroup.transform.localScale = Vector3.one * 0.8f;
			titleCanvasGroup.alpha = 0f;
			alphaTimer = 0f;
		}
	}

	private void SetGraveyardText()
	{
		if (numTimesShowed <= 0)
		{
			t_tier.text = string.Empty;
			t_title.text = cryptTitle.GetLocalizedString();
		}
		else
		{
			SetMapText();
		}
		numTimesShowed++;
	}

	private void SetMapText()
	{
		LocalizedString localizedStringReference = LocalizationUtility.GetLocalizedStringReference("Other", "TIER_SMART");
		t_tier.text = localizedStringReference.GetLocalizedString(new Dictionary<string, string> { { "tier", (runConfig.mapTierIndex + 1).ToString() } });
		t_tier.color = MyColorUtility.GetTierColor(runConfig.mapTierIndex);
		t_title.text = GetTitle();
	}

	private void Update()
	{
		if (done || !started)
		{
			return;
		}
		totalTimer += MyTime.deltaTime;
		if (totalTimer < delay)
		{
			return;
		}
		if (!hasPlayedSfx)
		{
			hasPlayedSfx = true;
			textSfx.Play();
		}
		if (alphaTimer < 1f && !isFading)
		{
			alphaTimer = Mathf.Clamp01(alphaTimer + MyTime.deltaTime / fadeTime);
			titleCanvasGroup.alpha = Easing.InOutQuad(alphaTimer);
			if (alphaTimer >= 0.3f && !isTyping)
			{
				StartCoroutine(TypeDescription());
			}
		}
		titleCanvasGroup.transform.localScale = Vector3.Lerp(titleCanvasGroup.transform.localScale, Vector3.one, MyTime.deltaTime * 0.75f);
		if (totalTimer > delay + fadeTime + visibleTime)
		{
			isFading = true;
			if (alphaTimer > 0f)
			{
				alphaTimer = Mathf.Clamp01(alphaTimer - MyTime.deltaTime / fadeTime);
				titleCanvasGroup.alpha = Easing.InOutQuad(alphaTimer);
			}
			if (alphaTimer <= 0f)
			{
				done = true;
				base.gameObject.SetActive(value: false);
			}
		}
	}

	private IEnumerator TypeDescription()
	{
		isTyping = true;
		string description = GetDescription();
		t_description.text = "";
		t_description.gameObject.SetActive(value: true);
		for (int i = 0; i < description.Length; i++)
		{
			t_description.text += description[i];
			letterSfx.Play();
			yield return new WaitForSeconds(0.05f);
		}
	}

	private string GetTitle()
	{
		if (MapController.IsFinalBossStage())
		{
			return LocalizationUtility.GetLocalizedStringReference("Maps", "MAP_RIFT").GetLocalizedString(new Dictionary<string, string> { { "mapname", runConfig.mapData.GetName() } });
		}
		return MapController.currentStage.GetName();
	}

	private string GetDescription()
	{
		if (MapController.currentMap.eMap == EMap.Graveyard && numDescriptionsShowed++ == 0)
		{
			return cryptDesc.GetLocalizedString();
		}
		if (MapController.IsFinalBossStage())
		{
			return "???";
		}
		return MapController.currentStage.GetDescription();
	}
}
