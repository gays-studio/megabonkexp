using System.Collections.Generic;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapStatsInfoUi : MonoBehaviour
{
	public TextMeshProUGUI t_mapName;

	public TextMeshProUGUI t_mapRuns;

	public TextMeshProUGUI t_tier;

	public TextMeshProUGUI t_highscore;

	public TextMeshProUGUI t_fastestTime;

	public RawImage characterIconPrefab;

	public RawImage mapIcon;

	private List<RawImage> characterIcons;

	private EMap currentMap;

	private int currentTier;

	private void Awake()
	{
		MapSelectionUi.A_RunConfigChanged += OnRunConfigChanged;
	}

	private void OnDestroy()
	{
		MapSelectionUi.A_RunConfigChanged -= OnRunConfigChanged;
	}

	private void OnRunConfigChanged(RunConfig runConfig)
	{
		SetConfig(runConfig);
	}

	public void SetConfig(RunConfig runConfig)
	{
		mapIcon.texture = runConfig.mapData.GetIcon();
		t_mapName.text = runConfig.mapData.GetName() ?? "";
		t_tier.text = $"{LocalizationUtility.GetLocalizedString("Other", "TIER", "Tier", useEnglishDefaultIfAvailable: false)} {runConfig.mapTierIndex + 1}";
		t_tier.color = Color.Lerp(MyColorUtility.GetTierColor(runConfig.mapTierIndex), Color.white, 0.25f);
		t_mapRuns.text = $"{SaveManager.Instance.progression.menuMeta.GetMapProgress(runConfig.mapData.eMap).GetNumTierRuns(runConfig.mapTierIndex)} {LocalizationUtility.GetLocalizedString("Other", "RUNS", "Runs", useEnglishDefaultIfAvailable: false)}";
		if (characterIcons == null)
		{
			characterIcons = new List<RawImage> { characterIconPrefab };
		}
		MapProgress mapProgress = SaveManager.Instance.progression.menuMeta.GetMapProgress(runConfig.mapData.eMap);
		t_highscore.text = mapProgress.GetTierHighscoreString(runConfig.mapTierIndex);
		t_fastestTime.text = mapProgress.GetTierFastestTimeString(runConfig.mapTierIndex);
		foreach (RawImage characterIcon in characterIcons)
		{
			characterIcon.gameObject.SetActive(false);
		}
		List<ECharacter> tierCompletionCharacters = SaveManager.Instance.progression.menuMeta.GetMapProgress(currentMap).GetTierCompletionCharacters(runConfig.mapTierIndex);
		for (int i = 0; i < tierCompletionCharacters.Count; i++)
		{
			if (i >= characterIcons.Count)
			{
				RawImage item = UnityEngine.Object.Instantiate(characterIconPrefab, characterIconPrefab.transform.parent);
				characterIcons.Add(item);
			}
			characterIcons[i].gameObject.SetActive(true);
			characterIcons[i].texture = DataManager.Instance.GetCharacterData(tierCompletionCharacters[i]).GetIcon();
		}
		currentMap = runConfig.mapData.eMap;
		currentTier = runConfig.mapTierIndex;
	}
}
