using System;
using System.Collections.Generic;
using System.Reflection;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Rewired;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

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

	public List<BetterSetting> settings = new List<BetterSetting>();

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
		if ((bool)Instance)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Instance = this;
		MyButtonSettingRes.A_Clicked += OnResButtonClicked;
		CurrentSettings.A_ResolutionChanged += OnResChanged;
	}

	private void Start()
	{
		if (Instance == this)
		{
			UpdateSettings();
		}
		settingsWindow.FindAllButtonsInWindow();
	}

	private void OnEnable()
	{
		Invoke("Rebuild", 0.01f);
	}

	private void Rebuild()
	{
		UiUtility.RebuildUi(base.transform);
	}

	private void OnDisable()
	{
		SaveManager.Instance.SaveConfig();
		if (KeyListener.hasChangedKey)
		{
			KeyListener.hasChangedKey = false;
			if (ReInput.isReady)
			{
				ReInput.userDataStore.Save();
			}
		}
	}

	private void OnDestroy()
	{
		MyButtonSettingRes.A_Clicked -= OnResButtonClicked;
		CurrentSettings.A_ResolutionChanged -= OnResChanged;
	}

	private void UpdateSettings()
	{
		CreateGenericSettings(CurrentSettings.Instance.BetterUpdateCfSettings, gameContent, SaveManager.Instance.config.cfGameSettings);
		CreateGenericSettings(CurrentSettings.Instance.BetterUpdateCfSettings, videoContent, SaveManager.Instance.config.cfVideoSettings);
		CreateGenericSettings(CurrentSettings.Instance.BetterUpdateCfSettings, controlContent, SaveManager.Instance.config.cfControlSettings);
		CreateGenericSettings(CurrentSettings.Instance.BetterUpdateCfSettings, audioContent, SaveManager.Instance.config.cfAudioSettings);
		CreateGenericSettings(CurrentSettings.Instance.BetterUpdateCfSettings, visualsContent, SaveManager.Instance.config.cfVisualsSettings);
		CreateGenericSettings(CurrentSettings.Instance.BetterUpdateCfSettings, otherContent, SaveManager.Instance.config.cfOtherSettings);
		btn_resetSettings.transform.SetSiblingIndex(gameContent.childCount - 1);
		b_resetControls.transform.SetSiblingIndex(controlContent.childCount - 1);
		gameContentNav.Refresh();
		settingsNav.Refresh();
	}

	private void CreateGenericSettings(Action<string, object, CFSettings> saveAction, Transform contentParent, CFSettings cfSettings)
	{
		List<SettingHeader> headers = cfSettings.GetHeaders();
		int index = 0;
		FieldInfo[] fields = cfSettings.GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			SettingHeader settingHeader = headers.Find((SettingHeader h) => h.index == index);
			if (settingHeader != null)
			{
				GameObject obj = UnityEngine.Object.Instantiate(headerPrefab, contentParent);
				obj.GetComponent<SettingsHeaderMonoObject>().Set(settingHeader);
				LocalizeStringEvent componentInChildren = obj.GetComponentInChildren<LocalizeStringEvent>();
				if (componentInChildren != null)
				{
					LocalizedString localizedString = new LocalizedString();
					localizedString.TableReference = "SettingsHeaders";
					localizedString.TableEntryReference = settingHeader.header;
					componentInChildren.StringReference = localizedString;
					componentInChildren.RefreshString();
				}
				else
				{
					Debug.LogWarning("No LocalizeStringEvent found on prefab.");
				}
			}
			string name = fieldInfo.Name;
			object value = fieldInfo.GetValue(cfSettings);
			SettingType settingType = ConfigSettingsUtility.GetSettingType(fieldInfo);
			GameObject obj2 = UnityEngine.Object.Instantiate(GetSettingPrefab(settingType), contentParent);
			settings.Add(obj2.GetComponent<BetterSetting>());
			BetterSetting component = obj2.GetComponent<BetterSetting>();
			if (component != null)
			{
				component.SetSetting(saveAction, name, value, this, cfSettings);
			}
			index++;
		}
		contentParent.GetComponent<TabsExplicitNavigation>().Refresh();
	}

	private GameObject GetSettingPrefab(SettingType settingType)
	{
		switch (settingType)
		{
		case SettingType.Enum:
			return enumPrefab;
		case SettingType.Slider:
			return sliderPrefab;
		case SettingType.Resolution:
			return resolutionPrefab;
		case SettingType.Control:
			return controlPrefab;
		case SettingType.Language:
			return languagePrefab;
		case SettingType.ControlNew:
			return controlPrefabNew;
		case SettingType.ControllerDisplay:
			return controllerDisplayPrefab;
		default:
			throw new Exception("OK MAN");
		}
	}

	public void TryResetSaveFile()
	{
		AlwaysUi.Instance.dynamicWindows.NewWindowPrompt(LocalizationUtility.GetLocalizedString("MainMenuOther", "WARNING"), LocalizationUtility.GetLocalizedString("DynamicWindows", "RESET_SAVE_FILE"), ResetSaveFile);
	}

	public void ResetControls()
	{
		foreach (ControllerType value in Enum.GetValues(typeof(ControllerType)))
		{
			ReInput.players.GetPlayer(0).controllers.maps.LoadDefaultMaps(value);
		}
		AudioManager.Instance.uiAbort.Play();
		RefreshSettings();
		KeyListener.hasChangedKey = true;
		A_ResetRewiredControls?.Invoke();
	}

	private void ResetSaveFile()
	{
		SaveManager.Instance.NewSaveConfig();
		CurrentSettings.Instance.UpdateSave();
		RefreshSettings();
		AudioManager.Instance.uiAbort.Play();
	}

	public void RefreshSettings()
	{
		foreach (BetterSetting setting in settings)
		{
			if (!(setting == null))
			{
				setting.UpdateValue();
			}
		}
	}

	public void SyncSteamAchievements()
	{
		AlwaysUi.Instance.dynamicWindows.NewWindowPrompt(localizedSyncAchievementsHeader.GetLocalizedString(), localizedSyncAchievementsPrompt.GetLocalizedString(), SyncAchievements);
	}

	private void SyncAchievements()
	{
		MyAchievements.SyncToSteamAchievements();
		MyStats.SynToSteamStats();
	}

	private void OnResButtonClicked()
	{
		AlwaysUi.Instance.resolutionWindow.SetActive(true);
	}

	private void OnResChanged(int resIndex)
	{
		RefreshSettings();
	}
}
