using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts._Data.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

public class QuestsWindowNew : Window
{
	public Button backBtn;

	public GameObject questPrefab;

	public GameObject tabPrefab;

	public ButtonNavigationSelectionOnly tabNavigation;

	public TabVerticalNavigation tabVertNavigation;

	public LocalizedString localizedGeneral;

	public LocalizedString localizedCharacters;

	public LocalizedString localizedWeapons;

	public LocalizedString localizedChallenges;

	public LocalizedString localizedItems;

	public LocalizedString localizedTomes;

	public LocalizedString localizedSkins;

	public LocalizedString localizedHats;

	private List<MyButtonQuest> questButtons;

	private EAchievementType achievementTab;

	public RawImage progressBar;

	public TextMeshProUGUI t_totalProgress;

	public MyButtonToggle toggleHideCompleted;

	private List<EAchievementType> tabsEnums;

	private new void Awake()
	{
		base.Awake();
		CreateTabs();
	}

	private new void Start()
	{
		base.Start();
		achievementTab = EAchievementType.Characters;
		toggleHideCompleted.Set(SaveManager.Instance.config.otherSettings.hideCompletedQuests);
		Refresh();
		tabNavigation.ButtonPressed(0, true);
		tabVertNavigation.Set(tabNavigation.GetSelectedButton());
		MyButtonQuest.A_Hover = (Action<MyButtonQuest>)Delegate.Combine(MyButtonQuest.A_Hover, new Action<MyButtonQuest>(OnQuestButtonHover));
		ButtonNavigationSelectionOnly buttonNavigationSelectionOnly = tabNavigation;
		buttonNavigationSelectionOnly.A_ButtonSelected = (Action<int>)Delegate.Combine(buttonNavigationSelectionOnly.A_ButtonSelected, new Action<int>(OnTabSelected));
		MyButtonToggle myButtonToggle = toggleHideCompleted;
		myButtonToggle.A_Toggled = (Action<bool>)Delegate.Combine(myButtonToggle.A_Toggled, new Action<bool>(OnToggle));
		SaveManager.Instance.progression.menuMeta.hasVisitedQuests = true;
	}

	private new void OnEnable()
	{
		base.OnEnable();
		Refresh();
		int num = MyAchievements.NumCompletedAchievements();
		int num2 = MyAchievements.NumTotalAchievements();
		t_totalProgress.text = $"{num:N0}/{num2:N0}";
		float num3 = (float)num / (float)num2;
		progressBar.transform.localScale = new Vector3(num3, 1f, 1f);
		progressBar.color = MyColorUtility.GetRedToGreenGradient(num3);
	}

	private new void OnDestroy()
	{
		base.OnDestroy();
		MyButtonQuest.A_Hover = (Action<MyButtonQuest>)Delegate.Remove(MyButtonQuest.A_Hover, new Action<MyButtonQuest>(OnQuestButtonHover));
		ButtonNavigationSelectionOnly buttonNavigationSelectionOnly = tabNavigation;
		buttonNavigationSelectionOnly.A_ButtonSelected = (Action<int>)Delegate.Remove(buttonNavigationSelectionOnly.A_ButtonSelected, new Action<int>(OnTabSelected));
		MyButtonToggle myButtonToggle = toggleHideCompleted;
		myButtonToggle.A_Toggled = (Action<bool>)Delegate.Remove(myButtonToggle.A_Toggled, new Action<bool>(OnToggle));
	}

	private void OnToggle(bool on)
	{
		Refresh();
		SaveManager.Instance.config.otherSettings.hideCompletedQuests = on;
	}

	private void Refresh()
	{
		List<MyAchievement> list = DataManager.Instance.unsortedAchievements.Where((MyAchievement a) => a.achievementType == achievementTab && a.isEnabled).ToList();
		list.Sort(delegate(MyAchievement a, MyAchievement b)
		{
			bool flag = a.IsUnlocked() && !a.IsClaimed();
			bool flag2 = b.IsUnlocked() && !b.IsClaimed();
			if (flag != flag2)
			{
				return (!flag) ? 1 : (-1);
			}
			if (toggleHideCompleted.IsOn())
			{
				int num2 = a.IsClaimed().CompareTo(b.IsClaimed());
				if (num2 != 0)
				{
					return num2;
				}
			}
			return a.CompareTo(b);
		});
		if (questButtons == null)
		{
			questButtons = new List<MyButtonQuest>();
			questButtons.Add(questPrefab.GetComponent<MyButtonQuest>());
		}
		foreach (MyButtonQuest questButton in questButtons)
		{
			questButton.gameObject.SetActive(false);
		}
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].IsVisible())
			{
				if (num >= questButtons.Count)
				{
					MyButtonQuest component = UnityEngine.Object.Instantiate(questPrefab, questPrefab.transform.parent).GetComponent<MyButtonQuest>();
					questButtons.Add(component);
				}
				questButtons[num].gameObject.SetActive(true);
				questButtons[num].Set(list[i]);
				num++;
			}
		}
	}

	private void CreateTabs()
	{
		Array values = Enum.GetValues(typeof(EAchievementType));
		tabsEnums = new List<EAchievementType>();
		foreach (EAchievementType type in values)
		{
			if (DataManager.Instance.unsortedAchievements.Any((MyAchievement a) => a.achievementType == type && a.isEnabled && a.IsVisible()))
			{
				tabsEnums.Add(type);
			}
		}
		tabsEnums.Sort((EAchievementType a, EAchievementType b) => GetAchievementTypeIndex((int)a).CompareTo(GetAchievementTypeIndex((int)b)));
		for (int i = 0; i < tabsEnums.Count; i++)
		{
			GameObject gameObject = ((i != 0) ? UnityEngine.Object.Instantiate(tabPrefab, tabPrefab.transform.parent) : tabPrefab);
			MyButtonTabsQuest component = gameObject.GetComponent<MyButtonTabsQuest>();
			component.text.GetComponent<LocalizeStringEvent>().StringReference = GetTabLocalizedString(tabsEnums[i]);
			component.Set(tabsEnums[i]);
		}
		for (int j = 0; j < tabsEnums.Count; j++)
		{
			Button component2 = tabNavigation.transform.GetChild(j).GetComponent<Button>();
			Navigation navigation = component2.navigation;
			if (j > 0)
			{
				navigation.selectOnLeft = tabNavigation.transform.GetChild(j - 1).GetComponent<Button>();
			}
			if (j < tabsEnums.Count - 1)
			{
				navigation.selectOnRight = tabNavigation.transform.GetChild(j + 1).GetComponent<Button>();
			}
			if (j >= tabsEnums.Count - 1)
			{
				navigation.selectOnRight = backBtn;
			}
			component2.navigation = navigation;
		}
	}

	private void OnTabSelected(int index)
	{
		achievementTab = tabsEnums[index];
		Refresh();
		tabVertNavigation.Set(tabNavigation.GetSelectedButton());
	}

	private void OnQuestButtonHover(MyButtonQuest btn)
	{
		startBtn = btn;
	}

	private int GetAchievementTypeIndex(int index)
	{
		switch (index)
		{
		case 0:
			return 4;
		case 1:
			return 0;
		case 2:
			return 1;
		case 3:
			return 5;
		case 4:
			return 3;
		case 5:
			return 2;
		case 6:
			return 6;
		case 7:
			return 7;
		default:
			return -1;
		}
	}

	private LocalizedString GetTabLocalizedString(EAchievementType achType)
	{
		switch (achType)
		{
		case EAchievementType.General:
			return localizedGeneral;
		case EAchievementType.Characters:
			return localizedCharacters;
		case EAchievementType.Weapons:
			return localizedWeapons;
		case EAchievementType.Challenges:
			return localizedChallenges;
		case EAchievementType.Items:
			return localizedItems;
		case EAchievementType.Tomes:
			return localizedTomes;
		case EAchievementType.Skins:
			return localizedSkins;
		case EAchievementType.Hats:
			return localizedHats;
		default:
			return null;
		}
	}
}
