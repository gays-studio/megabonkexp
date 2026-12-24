using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes;
using Assets.Scripts.Settings___Saves;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSettingsTypes;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Localization.Settings;

public class CurrentSettings : MonoBehaviour
{
	public AudioMixer audioMixer;

	public Material warningMaterial;

	public static CurrentSettings Instance;

	public static Action<EControllerType> A_ControllerTypeChanged;

	public static Action<string, object, object> A_SettingUpdated;

	public static Action<int> A_ResolutionChanged;

	private Resolution resolutionBeforeMonitorChange;

	private static bool firstResolutionChange = true;

	private void Awake()
	{
		if ((bool)Instance)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Instance = this;
		SaveManager.A_SavesLoaded = (Action)Delegate.Combine(SaveManager.A_SavesLoaded, new Action(UpdateSave));
		if (SaveManager.loaded)
		{
			UpdateSave();
		}
	}

	private void Start()
	{
		Invoke("RefreshAudioMixer", 0f);
	}

	private void OnDestroy()
	{
		SaveManager.A_SavesLoaded = (Action)Delegate.Remove(SaveManager.A_SavesLoaded, new Action(UpdateSave));
	}

	public void UpdateSave()
	{
		FieldInfo[] fields = typeof(CFGameSettings).GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			string name = fieldInfo.Name;
			object value = fieldInfo.GetValue(SaveManager.Instance.config.cfGameSettings);
			BetterUpdateCfSettings(name, value, SaveManager.Instance.config.cfGameSettings);
		}
		fields = typeof(CFVideoSettings).GetFields();
		foreach (FieldInfo fieldInfo2 in fields)
		{
			string name2 = fieldInfo2.Name;
			object value2 = fieldInfo2.GetValue(SaveManager.Instance.config.cfVideoSettings);
			BetterUpdateCfSettings(name2, value2, SaveManager.Instance.config.cfVideoSettings);
		}
		fields = typeof(CFControlSettings).GetFields();
		foreach (FieldInfo fieldInfo3 in fields)
		{
			string name3 = fieldInfo3.Name;
			object value3 = fieldInfo3.GetValue(SaveManager.Instance.config.cfControlSettings);
			BetterUpdateCfSettings(name3, value3, SaveManager.Instance.config.cfControlSettings);
		}
		fields = typeof(CFAudioSettings).GetFields();
		foreach (FieldInfo fieldInfo4 in fields)
		{
			string name4 = fieldInfo4.Name;
			object value4 = fieldInfo4.GetValue(SaveManager.Instance.config.cfAudioSettings);
			BetterUpdateCfSettings(name4, value4, SaveManager.Instance.config.cfAudioSettings);
		}
		fields = typeof(CFVisualsSettings).GetFields();
		foreach (FieldInfo fieldInfo5 in fields)
		{
			string name5 = fieldInfo5.Name;
			object value5 = fieldInfo5.GetValue(SaveManager.Instance.config.cfVisualsSettings);
			BetterUpdateCfSettings(name5, value5, SaveManager.Instance.config.cfVisualsSettings);
		}
		fields = typeof(CFOtherSettings).GetFields();
		foreach (FieldInfo fieldInfo6 in fields)
		{
			string name6 = fieldInfo6.Name;
			object value6 = fieldInfo6.GetValue(SaveManager.Instance.config.cfOtherSettings);
			BetterUpdateCfSettings(name6, value6, SaveManager.Instance.config.cfOtherSettings);
		}
		SaveManager.Instance.SaveConfig();
		if (Application.platform == RuntimePlatform.OSXPlayer)
		{
			MyLogger.LogInBuild("im on osx, setting vsync on and capping fps");
			UpdateVSync(1);
			UpdateMaxFps(60);
		}
	}

	public void BetterUpdateCfSettings(string settingName, object value, CFSettings cfSettings)
	{
		FieldInfo field = cfSettings.GetType().GetField(settingName);
		object value2 = field.GetValue(cfSettings);
		field.SetValue(cfSettings, value);
		OnSettingUpdated(settingName, value, value2);
	}

	private void OnSettingUpdated(string name, object value, object oldValue)
	{
		switch (name)
		{
		case "resolution":
			UpdateResolution((int)value, (int)oldValue);
			break;
		case "target_monitor":
			UpdateMonitor((int)value, (int)oldValue);
			break;
		case "fullscreen_mode":
			UpdateFullscreenMode((int)value);
			break;
		case "vsync":
			UpdateVSync((int)value);
			break;
		case "fps_limit":
			UpdateMaxFps((int)(float)value);
			break;
		case "shadow_quality":
			UpdateShadowQuality((int)value);
			break;
		case "shadow_resolution":
			UpdateShadowResolution((int)value);
			break;
		case "texture_quality":
			UpdateTextureQuality((int)value);
			break;
		case "anti_aliasing":
			UpdateAntiAliasing((int)value);
			break;
		case "soft_particles":
			UpdateSoftParticles((int)value);
			break;
		case "master_volume":
			UpdateMixerVolume((float)value, "MasterVolume");
			break;
		case "music":
			UpdateMixerVolume((float)value, "MusicVolume");
			break;
		case "game_sfx":
			UpdateMixerVolume((float)value, "GameSfxVolume");
			break;
		case "ambience":
			UpdateMixerVolume((float)value, "AmbienceVolume");
			break;
		case "ui":
			UpdateMixerVolume((float)value, "UiVolume");
			break;
		case "controller_type":
			A_ControllerTypeChanged?.Invoke((EControllerType)(int)value);
			break;
		case "input_delay":
			UpdateInputDelay((int)(float)value);
			break;
		case "language":
			UpdateLanguage((int)value);
			break;
		case "skip_chest_animation":
			UpdateSkipChestAnimation((int)value);
			break;
		case "warning_color":
			UpdateWarningColor((int)value);
			break;
		}
		A_SettingUpdated?.Invoke(name, oldValue, value);
	}

	private void UpdateInputDelay(int i)
	{
		QualitySettings.maxQueuedFrames = Mathf.Clamp(i, 0, 6);
	}

	private void UpdateLanguage(int i)
	{
		var locales = LocalizationSettings.AvailableLocales.Locales;
		if (i >= 0 && locales != null && i < locales.Count)
		{
			LocalizationSettings.Instance.SetSelectedLocale(locales[i]);
		}
	}

	private void UpdateSkipChestAnimation(int i)
	{
		if (i != 0 && !SaveManager.Instance.config.preferences.hasShownWarningForChestSkip)
		{
			SaveManager.Instance.config.preferences.hasShownWarningForChestSkip = true;
			AlwaysUi.Instance.dynamicWindows.NewWindow(LocalizationUtility.GetLocalizedString("MainMenuOther", "WARNING"), LocalizationUtility.GetLocalizedString("DynamicWindows", "CHESTSKIPWARNING"));
		}
	}

	private void UpdateWarningColor(int i)
	{
		Color warningColor = MyColorUtility.GetWarningColor((EHpBarColor)i);
		warningMaterial.SetColor("_MainColor", new Color(warningColor.r, warningColor.g, warningColor.b, 0.5f));
	}

	private void UpdateResolution(int index, int oldValue)
	{
		StartCoroutine(DoUpdateResolution(index, oldValue));
	}

	private void UpdateMonitor(int index, int oldValue)
	{
		StartCoroutine(DoUpdateTargetMonitor(index, oldValue));
	}

	private IEnumerator DoUpdateResolution(int index, int oldValue)
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		// The browser page owns the canvas size; Screen.resolutions/resolution
		// switching is not applicable on WebGL (and can index an empty array).
		yield break;
#else
		Resolution[] myResolutions = ConfigSettingsUtility.GetMyResolutions();
		if (index < 0 || index >= myResolutions.Length || index == -1)
		{
			for (int i = 0; i < myResolutions.Length; i++)
			{
				if (ConfigSettingsUtility.AreResolutionSame(Screen.currentResolution, myResolutions[i]))
				{
					SaveManager.Instance.config.cfVideoSettings.resolution = i;
					yield break;
				}
			}
		}
		if (!myResolutions[index].Equals(Screen.currentResolution))
		{
			SetResolution(index);
			if (index != oldValue)
			{
				ResolutionListener.Instance.NewResolution(index, oldValue, RevertResolution, AcceptResolution);
			}
		}
#endif
	}

	private void AcceptResolution(int newValue)
	{
		SaveManager.Instance.config.cfVideoSettings.resolution = newValue;
		A_ResolutionChanged?.Invoke(newValue);
	}

	private void RevertResolution(int oldValue)
	{
		SaveManager.Instance.config.cfVideoSettings.resolution = oldValue;
		SaveManager.Instance.SaveConfig();
		SetResolution(oldValue);
	}

	private IEnumerator DoUpdateTargetMonitor(int index, int oldValue)
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		// WebGL has no multi-monitor support (Screen.GetDisplayLayout throws).
		yield break;
#else
		if (index == MonitorController.GetCurrentDisplayIndex())
		{
			yield break;
		}
		List<DisplayInfo> list = new List<DisplayInfo>();
		Screen.GetDisplayLayout(list);
		if (list.Count == 0)
		{
			Debug.LogError("No monitors found...");
			yield break;
		}
		if (index < 0 || index >= list.Count)
		{
			BetterUpdateCfSettings("target_monitor", 0, SaveManager.Instance.config.cfVideoSettings);
			yield break;
		}
		MonitorController.UseMonitor(list[index]);
		if (index != oldValue)
		{
			ResolutionListener.Instance.NewResolution(index, oldValue, RevertTargetMonitor, AcceptTargetMonitor);
		}
#endif
	}

	private void AcceptTargetMonitor(int newValue)
	{
		SaveManager.Instance.config.cfVideoSettings.target_monitor = newValue;
		Resolution[] myResolutions = ConfigSettingsUtility.GetMyResolutions();
		for (int i = 0; i < myResolutions.Length; i++)
		{
			if (Screen.currentResolution.Equals(myResolutions[i]))
			{
				BetterUpdateCfSettings("resolution", i, SaveManager.Instance.config.cfVideoSettings);
			}
		}
		Settings.Instance.RefreshSettings();
	}

	private void RevertTargetMonitor(int oldValue)
	{
		SaveManager.Instance.config.cfVideoSettings.target_monitor = oldValue;
		SaveManager.Instance.SaveConfig();
		StartCoroutine(DoUpdateTargetMonitor(oldValue, oldValue));
		Settings.Instance.RefreshSettings();
	}

	private void SetResolution(int index)
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		// The browser page controls the drawing buffer size; resizing via
		// Screen.SetResolution would shrink the canvas to a fixed size.
		return;
#else
		Resolution[] myResolutions = ConfigSettingsUtility.GetMyResolutions();
		Screen.SetResolution(myResolutions[index].width, myResolutions[index].height, (FullScreenMode)SaveManager.Instance.config.cfVideoSettings.fullscreen_mode);
#endif
	}

	private IEnumerator MoveToPrimaryDisplay()
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		yield break;
#else
		List<DisplayInfo> list = new List<DisplayInfo>();
		Screen.GetDisplayLayout(list);
		if (list != null && list.Count >= 2)
		{
			DisplayInfo display = list[0];
			Vector2Int position = new Vector2Int(list[0].width / 2, list[0].height / 2);
			yield return Screen.MoveMainWindowTo(in display, position);
		}
#endif
	}

	private void UpdateFullscreenMode(int i)
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		// Avoid Unity's deferred requestFullscreen on the first click; the page
		// provides its own fullscreen button and fills the viewport.
		return;
#else
		Screen.fullScreenMode = (FullScreenMode)i;
#endif
	}

	private void UpdateVSync(int i)
	{
		QualitySettings.vSyncCount = i;
	}

	private void UpdateMaxFps(int i)
	{
		Application.targetFrameRate = i;
	}

	private void UpdateShadowQuality(int i)
	{
		QualitySettings.shadows = (UnityEngine.ShadowQuality)i;
		QualitySettings.shadowCascades = i * 2;
	}

	private void UpdateShadowResolution(int i)
	{
		QualitySettings.shadowResolution = (UnityEngine.ShadowResolution)i;
		QualitySettings.shadowDistance = i * 40;
	}

	private void UpdateTextureQuality(int i)
	{
		QualitySettings.globalTextureMipmapLimit = 3 - i;
	}

	private void UpdateAntiAliasing(int i)
	{
		if (i == 0)
		{
			QualitySettings.antiAliasing = 0;
		}
		else
		{
			QualitySettings.antiAliasing = (int)Mathf.Pow(2f, i);
		}
	}

	private void UpdateSoftParticles(int b)
	{
		QualitySettings.softParticles = b == 1;
	}

	public void UpdateMixerVolume(float f, string groupVolumeName)
	{
		audioMixer.SetFloat(groupVolumeName, SliderToDb(f));
	}

	private float SliderToDb(float sliderValue)
	{
		if (sliderValue <= 0.0001f)
		{
			return -80f;
		}
		return Mathf.Log10(sliderValue) * 20f;
	}

	private void RefreshAudioMixer()
	{
		if (!(SaveManager.Instance == null) && SaveManager.Instance.config != null)
		{
			FieldInfo[] fields = typeof(CFAudioSettings).GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				string name = fieldInfo.Name;
				object value = fieldInfo.GetValue(SaveManager.Instance.config.cfAudioSettings);
				BetterUpdateCfSettings(name, value, SaveManager.Instance.config.cfAudioSettings);
			}
		}
	}
}
