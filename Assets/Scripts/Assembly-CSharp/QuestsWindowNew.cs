using System.Collections.Generic;
using Assets.Scripts._Data.Progression;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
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
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23B2F78) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private new void OnEnable()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B3A01) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private new void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x23B3BB7) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	private void OnToggle(bool on)
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x23B3E2B) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23B34E9) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void CreateTabs()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B2603) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void OnTabSelected(int index)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B3F5C) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private void OnQuestButtonHover(MyButtonQuest btn)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x23B3FA4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private int GetAchievementTypeIndex(int index)
	{
		throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x23B3FB3) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private LocalizedString GetTabLocalizedString(EAchievementType achType)
	{
		throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x23B3EB3) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
