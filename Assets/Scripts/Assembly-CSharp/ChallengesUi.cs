using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChallengesUi : Window
{
	public GameObject challengeButtonPrefab;

	public SelectionGroupToggleSingle challengesSelectionGroup;

	private List<SelectionGroupToggleSingleButtonChallenge> challengeButtons;

	public MapSelectionUi mapSelectionUi;

	public MyButton btn_confirm;

	private SelectionGroupToggleSingleButton hoverBtn;

	private Color completedColor;

	private Color notCompletedColor;

	public TextMeshProUGUI t_name;

	public TextMeshProUGUI t_stats;

	public TextMeshProUGUI t_description;

	public TextMeshProUGUI t_silver;

	public TextMeshProUGUI t_completed;

	public TextMeshProUGUI t_author;

	public TextMeshProUGUI t_header;

	public TextMeshProUGUI t_winCondition;

	public TextMeshProUGUI t_reward;

	public TextMeshProUGUI t_leaderboards;

	private new void Awake()
	{
		base.Awake();
		SelectionGroupToggleSingle selectionGroupToggleSingle = challengesSelectionGroup;
		selectionGroupToggleSingle.A_ButtonSelected = (Action<SelectionGroupToggleSingleButton>)Delegate.Combine(selectionGroupToggleSingle.A_ButtonSelected, new Action<SelectionGroupToggleSingleButton>(OnChallengeSelected));
		SelectionGroupToggleSingleButtonChallenge.A_ChallengeHovered = (Action<SelectionGroupToggleSingleButtonChallenge>)Delegate.Combine(SelectionGroupToggleSingleButtonChallenge.A_ChallengeHovered, new Action<SelectionGroupToggleSingleButtonChallenge>(OnChallengeHovered));
	}

	private new void Start()
	{
		base.Start();
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "reward_icon", "<size=115%><sprite name=silver></size>" },
			{ "value", $"+{1f}%" }
		};
		t_reward.text = LocalizationUtility.GetLocalizedStringReference("ChallengesUi", "REWARD").GetLocalizedString(dictionary) + ":";
	}

	private new void OnDestroy()
	{
		base.OnDestroy();
		SelectionGroupToggleSingle selectionGroupToggleSingle = challengesSelectionGroup;
		selectionGroupToggleSingle.A_ButtonSelected = (Action<SelectionGroupToggleSingleButton>)Delegate.Remove(selectionGroupToggleSingle.A_ButtonSelected, new Action<SelectionGroupToggleSingleButton>(OnChallengeSelected));
		SelectionGroupToggleSingleButtonChallenge.A_ChallengeHovered = (Action<SelectionGroupToggleSingleButtonChallenge>)Delegate.Remove(SelectionGroupToggleSingleButtonChallenge.A_ChallengeHovered, new Action<SelectionGroupToggleSingleButtonChallenge>(OnChallengeHovered));
	}

	private void OnChallengeHovered(SelectionGroupToggleSingleButtonChallenge btn)
	{
		ChallengeData challengeData = btn.challengeData;
		hoverBtn = btn;
		if (challengeData == null)
		{
			SetEmpty();
			return;
		}
		if (!challengeData.CanShow())
		{
			SetHidden(challengeData);
			return;
		}
		t_completed.gameObject.SetActive(true);
		t_reward.gameObject.SetActive(true);
		t_leaderboards.gameObject.SetActive(true);
		t_name.text = challengeData.GetDisplayName() ?? "";
		UpdateStatsText(challengeData);
		if (!challengeData.localizedDescription.IsEmpty)
		{
			t_description.text = challengeData.GetUnlockDescription() ?? "";
		}
		else
		{
			t_description.text = "";
		}
		t_winCondition.text = challengeData.winCondition.GetDescription() ?? "";
		t_silver.text = "<sprite name=silver> <size=90%>" + challengeData.GetSilverMultiplier() + "x " + LocalizationUtility.GetStatName(EStat.SilverIncreaseMultiplier);
		if (string.IsNullOrEmpty(challengeData.suggestionAuthor))
		{
			t_author.text = "";
		}
		else
		{
			t_author.text = LocalizationUtility.GetLocalizedStringReference("ChallengesUi", "SUGGESTION").GetLocalizedString(new Dictionary<string, string> { { "name", challengeData.suggestionAuthor } });
		}
		t_reward.text = LocalizationUtility.GetLocalizedStringReference("ChallengesUi", "REWARD").GetLocalizedString(new Dictionary<string, string>
		{
			{ "reward_icon", "<size=115%><sprite name=silver></size>" },
			{ "value", "+1%" }
		});
		if (MyAchievements.IsUnlocked(challengeData))
		{
			t_completed.text = "<sprite name=\"check\" tint> <size=85%>" + LocalizationUtility.GetLocalizedString("Other", "COMPLETED", "Completed", useEnglishDefaultIfAvailable: false);
			t_completed.color = completedColor;
			t_reward.color = Color.white;
		}
		else
		{
			t_completed.text = "<sprite name=x> <size=85%>" + LocalizationUtility.GetLocalizedString("Other", "NOT_COMPLETED", "Not completed", useEnglishDefaultIfAvailable: false);
			t_completed.color = notCompletedColor;
			t_reward.color = Color.gray;
		}
	}

	private void UpdateStatsText(ChallengeData challengeData)
	{
		t_stats.text = "";
		List<StatModifier> list = new List<StatModifier>();
		List<StatModifier> list2 = new List<StatModifier>();
		ChallengeModifier[] challengeModifiers = challengeData.challengeModifiers;
		for (int i = 0; i < challengeModifiers.Length; i++)
		{
			StatModifier[] statModifiers = challengeModifiers[i].statModifiers;
			foreach (StatModifier statModifier in statModifiers)
			{
				if (IsNegativeModifier(statModifier))
				{
					list.Add(statModifier);
				}
				else
				{
					list2.Add(statModifier);
				}
			}
		}
		foreach (StatModifier item in list2)
		{
			TextMeshProUGUI textMeshProUGUI = t_stats;
			textMeshProUGUI.text = textMeshProUGUI.text + "<color=" + MyColorUtility.positiveColorString + ">" + StatUtility.EncapsulateNumber(StatUtility.GetModificationString(item, addOneToMultiplication: false), MyColorUtility.positiveColorString) + " " + Tooltip.GetTooltipString(item.stat, MyColorUtility.positiveColorString) + "\n";
		}
		foreach (StatModifier item2 in list)
		{
			TextMeshProUGUI textMeshProUGUI2 = t_stats;
			textMeshProUGUI2.text = textMeshProUGUI2.text + "<color=" + MyColorUtility.negativeColorString + ">" + StatUtility.EncapsulateNumber(StatUtility.GetModificationString(item2, addOneToMultiplication: false), MyColorUtility.negativeColorString) + " " + Tooltip.GetTooltipString(item2.stat, MyColorUtility.negativeColorString) + "\n";
		}
		t_stats.gameObject.SetActive(!string.IsNullOrEmpty(t_stats.text));
	}

	public static bool IsNegativeModifier(StatModifier statModifier)
	{
		bool flag = false;
		switch (statModifier.modifyType)
		{
		case EStatModifyType.Addition:
		case EStatModifyType.Flat:
			if (statModifier.modification < 0f)
			{
				flag = true;
			}
			break;
		case EStatModifyType.Multiplication:
			if (statModifier.modification < 1f)
			{
				flag = true;
			}
			break;
		}
		if (IsOppositeStat(statModifier.stat))
		{
			flag = !flag;
		}
		return flag;
	}

	private static bool IsOppositeStat(EStat stat)
	{
		switch (stat)
		{
		case EStat.ChestPriceMultiplier:
		case EStat.EnemyAmountMultiplier:
		case EStat.EnemySizeMultiplier:
		case EStat.EnemySpeedMultiplier:
		case EStat.EnemyHpMultiplier:
		case EStat.EnemyDamageMultiplier:
		case EStat.EnemyScalingMultiplier:
			return true;
		default:
			return false;
		}
	}

	private void SetEmpty()
	{
		t_name.text = "No challenges";
		t_stats.text = string.Empty;
		t_description.text = string.Empty;
		t_silver.text = string.Empty;
		t_author.text = string.Empty;
		t_winCondition.text = string.Empty;
		t_completed.gameObject.SetActive(false);
		t_reward.gameObject.SetActive(false);
		t_leaderboards.gameObject.SetActive(false);
		hoverBtn = null;
	}

	private void SetHidden(ChallengeData challengeData)
	{
		SetEmpty();
		t_name.text = "??";
		if (challengeData.prerequisiteChallenge != null && !MyAchievements.IsUnlocked(challengeData.prerequisiteChallenge))
		{
			t_description.text = LocalizationUtility.GetLocalizedStringReference("ChallengesUi", "REQUIREMENT_PRE").GetLocalizedString(new Dictionary<string, string> { 
			{
				"prerequisite",
				challengeData.prerequisiteChallenge.GetDisplayName() ?? ""
			} });
		}
		else
		{
			t_description.text = LocalizationUtility.GetLocalizedStringReference("ChallengesUi", "REQUIREMENT").GetLocalizedString(new Dictionary<string, string>
			{
				{
					"value",
					$"{MyStats.GetStat(EMyStat.challengesCompleted.ToString())}"
				},
				{
					"target_value",
					$"{challengeData.requiresNumChallengesCompleted}"
				}
			});
		}
	}

	private new void OnEnable()
	{
		base.OnEnable();
		Refresh();
	}

	private void Refresh()
	{
		if (challengeButtons == null)
		{
			challengeButtons = new List<SelectionGroupToggleSingleButtonChallenge>();
			challengeButtons.Add(challengeButtonPrefab.GetComponent<SelectionGroupToggleSingleButtonChallenge>());
		}
		foreach (SelectionGroupToggleSingleButtonChallenge challengeButton in challengeButtons)
		{
			challengeButton.gameObject.SetActive(false);
		}
		List<ChallengeData> list = mapSelectionUi.runConfig.stageData.challenges.Where((ChallengeData a) => a.isEnabled).ToList();
		list.Sort((ChallengeData a, ChallengeData b) => a.sortingOrder.CompareTo(b.sortingOrder));
		for (int i = 0; i < list.Count; i++)
		{
			if (i >= challengeButtons.Count)
			{
				SelectionGroupToggleSingleButtonChallenge component = UnityEngine.Object.Instantiate(challengeButtonPrefab, challengeButtonPrefab.transform.parent).GetComponent<SelectionGroupToggleSingleButtonChallenge>();
				challengeButtons.Add(component);
				Navigation navigation = challengeButtons[i].GetButton().navigation;
				navigation.selectOnUp = challengeButtons[i - 1].GetButton();
				challengeButtons[i].GetButton().navigation = navigation;
				Navigation navigation2 = challengeButtons[i - 1].GetButton().navigation;
				navigation2.selectOnDown = challengeButtons[i].GetButton();
				challengeButtons[i - 1].GetButton().navigation = navigation2;
			}
			challengeButtons[i].gameObject.SetActive(true);
			challengeButtons[i].Set(list[i]);
		}
		if (SaveManager.Instance.progression.menuMeta.mapsProgress.ContainsKey(mapSelectionUi.runConfig.mapData.eMap))
		{
			SaveManager.Instance.progression.menuMeta.mapsProgress[mapSelectionUi.runConfig.mapData.eMap].tierChallengeNotifications.Remove(mapSelectionUi.runConfig.mapTierIndex);
		}
		if (list.Count <= 0)
		{
			SetEmpty();
			startBtn = btn_confirm;
		}
		else
		{
			if (hoverBtn == null)
			{
				startBtn = challengeButtons[0];
			}
			UpdateStatsText(list[0]);
		}
		t_header.text = LocalizationUtility.GetLocalizedStringReference("ChallengesUi", "CHALLENGES_HEADER").GetLocalizedString(new Dictionary<string, string> { 
		{
			"tier",
			(mapSelectionUi.runConfig.mapTierIndex + 1).ToString()
		} });
	}

	public void SetNone()
	{
		challengesSelectionGroup.SetNone();
		mapSelectionUi.SetChallenge(null);
	}

	private void OnChallengeSelected(SelectionGroupToggleSingleButton btn)
	{
		SelectionGroupToggleSingleButtonChallenge selectionGroupToggleSingleButtonChallenge = btn as SelectionGroupToggleSingleButtonChallenge;
		if (selectionGroupToggleSingleButtonChallenge.isSelected)
		{
			mapSelectionUi.SetChallenge(selectionGroupToggleSingleButtonChallenge.challengeData);
		}
		else
		{
			mapSelectionUi.SetChallenge(null);
		}
		Navigation navigation = btn_confirm.GetButton().navigation;
		navigation.selectOnLeft = btn.GetButton();
		btn_confirm.GetButton().navigation = navigation;
		startBtn = btn;
	}

	public ChallengesUi()
	{
		completedColor = MyColorUtility.GetHexToColor("#00C4FF");
		notCompletedColor = MyColorUtility.GetHexToColor("#EC3434");
	}
}
