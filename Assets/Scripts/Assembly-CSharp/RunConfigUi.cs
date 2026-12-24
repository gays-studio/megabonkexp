using System.Collections.Generic;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Managers;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RunConfigUi : MonoBehaviour
{
	public TextMeshProUGUI t_mapName;

	public TextMeshProUGUI t_mapTier;

	public TextMeshProUGUI t_silverMultiplier;

	public TextMeshProUGUI t_challengeName;

	public TextMeshProUGUI t_challengeDescription;

	public Image mapOutline;

	public GameObject challenge;

	public GameObject challengeFailedOverlay;

	private void OnEnable()
	{
	}

	private void Start()
	{
		RunConfig runConfig = MapController.runConfig;
		mapOutline.material.SetColor("_Color", MyColorUtility.GetTierColor(runConfig.mapTierIndex));
		t_mapName.color = MyColorUtility.GetTierColor(runConfig.mapTierIndex);
		t_mapTier.color = MyColorUtility.GetTierColor(runConfig.mapTierIndex);
		t_mapName.text = runConfig.mapData.GetName();
		t_mapTier.text = LocalizationUtility.GetLocalizedString("Other", "TIER_SMART", new Dictionary<string, string> { { "tier", (runConfig.mapTierIndex + 1).ToString() } });
		t_silverMultiplier.text = $"<sprite name=silver> <size=90%>{runConfig.GetSilverMultiplier()}x";
		if (runConfig.challenge != null)
		{
			challenge.SetActive(value: true);
			t_challengeName.text = runConfig.challenge.GetDisplayName() ?? "";
			t_challengeDescription.text = runConfig.challenge.GetUnlockDescription();
		}
		UiUtility.RebuildUi(base.transform.parent);
	}

	private void Refresh()
	{
	}
}
