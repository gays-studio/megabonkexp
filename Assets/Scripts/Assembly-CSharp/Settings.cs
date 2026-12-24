using System;
using System.Collections.Generic;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI.Menu.Windows;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

public class Settings : MonoBehaviour
{
	public GameObject enumPrefab;

	public GameObject sliderPrefab;

	public GameObject resolutionPrefab;

	public GameObject controlPrefab;

	public GameObject controlPrefabNew;

	public GameObject controllerDisplayPrefab;

	public GameObject headerPrefab;

	public GameObject languagePrefab;

	public Transform videoContent;

	public Transform gameContent;

	public Transform audioContent;

	public Transform controlContent;

	public Transform visualsContent;

	public Transform otherContent;

	public List<BetterSetting> settings;

	public GameObject resolutionWindow;

	public Window settingsWindow;

	public GameObject btn_resetSettings;

	public GameObject b_resetControls;

	public TabsExplicitNavigation gameContentNav;

	public TabsExplicitNavigation settingsNav;

	public static Action A_ResetRewiredControls;

	public static Settings Instance;

	public LocalizedString localizedSyncAchievementsHeader;

	public LocalizedString localizedSyncAchievementsPrompt;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219B86F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219BAB4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnEnable()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219C3C8) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void Rebuild()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219C3D3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDisable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219C40B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x219C794) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void UpdateSettings()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x219BB6F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void CreateGenericSettings(Action<string, object, CFSettings> saveAction, Transform contentParent, CFSettings cfSettings)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x219CA0B) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private GameObject GetSettingPrefab(SettingType settingType)
	{
		throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x219D084) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void TryResetSaveFile()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219D1C7) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public void ResetControls()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219D2E9) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void ResetSaveFile()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219D761) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void RefreshSettings()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21971F4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SyncSteamAchievements()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219D9EB) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Localization.LocalizedString, actually {'this' (function parameter, type Settings)}) and cannot be created as IL.");
	}

	private void SyncAchievements()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219DAB9) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnResButtonClicked()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x219DB17) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type Settings)}) and cannot be created as IL.");
	}

	private void OnResChanged(int resIndex)
	{
		RefreshSettings();
	}

	public Settings()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x219DB79) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
