using System;
using System.Collections.Generic;
using System.Reflection;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSettingsTypes;
using Assets.Scripts.UI.Localization;
using Rewired;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace Assets.Scripts.Settings___Saves.SaveFiles
{
	public static class ConfigSettingsUtility
	{
		public static SettingType GetSettingType(FieldInfo field)
		{
			string name = field.Name;
			if (name == "resolution")
			{
				return SettingType.Resolution;
			}
			if (name == "language")
			{
				return SettingType.Language;
			}
			if (name == "controller")
			{
				return SettingType.ControllerDisplay;
			}
			if (field.FieldType == typeof(int[]))
			{
				return SettingType.Control;
			}
			if (field.FieldType == typeof(bool))
			{
				return SettingType.Enum;
			}
			if (field.FieldType == typeof(int))
			{
				return SettingType.Enum;
			}
			if (field.FieldType == typeof(float))
			{
				return SettingType.Slider;
			}
			return SettingType.ControlNew;
		}

		public static string CheckSettingName(string settingName)
		{
			if (settingName == "controller_sensitivity" || settingName == "pause_on_controller_disconnect")
			{
				return settingName;
			}
			return settingName.Replace("controller_", "").Replace("keyboard_", "");
		}

		public static string GetSettingDescription(string settingName)
		{
			return "Configure " + SettingNameToReadable(settingName);
		}

		public static string[] GetSettingValues(string settingName)
		{
			switch (settingName)
			{
			case "grass_quality":
				return Enum.GetNames(typeof(GrassQuality));
			case "bloom":
				return Enum.GetNames(typeof(Bloom));
			case "shadow_quality":
				return Enum.GetNames(typeof(global::ShadowQuality));
			case "anti_aliasing":
				return Enum.GetNames(typeof(AntiAliasing));
			case "controller":
				return GetControllers();
			case "language":
				return GetLanguageNames();
			case "target_monitor":
				return GetMonitorNames();
			case "controller_type":
				return Enum.GetNames(typeof(EControllerType));
			case "vsync":
				return Enum.GetNames(typeof(VSync));
			case "hp_bar_color":
			case "warning_color":
				return Enum.GetNames(typeof(EHpBarColor));
			case "resolution":
				return GetResolutionNames();
			case "texture_quality":
				return Enum.GetNames(typeof(TextureQuality));
			case "fullscreen_mode":
				return Enum.GetNames(typeof(FullScreenMode));
			case "enemy_targeting_mode":
				return Enum.GetNames(typeof(EEnemyTargetingMode));
			case "shadow_resolution":
				return Enum.GetNames(typeof(global::ShadowResolution));
			default:
				return Enum.GetNames(typeof(BoolSetting));
			}
		}

		public static bool GetSliderWholeNumbers(string settingName)
		{
			if (!(settingName == "fov") && !(settingName == "fps_limit") && !(settingName == "input_delay") && !(settingName == "max_splits") && !(settingName == "num_tomes"))
			{
				return settingName == "auto_select_after_level";
			}
			return true;
		}

		public static void GetSliderRange(string settingName, out float min, out float max)
		{
			min = 0f;
			max = 10f;
			switch (settingName)
			{
			case "difficulty":
			case "ui":
			case "xp_and_gold":
			case "music":
			case "random_enemy_targeting":
			case "ambience":
			case "controller_vibration":
			case "look_smoothing":
			case "crosshair_alpha":
			case "game_sfx":
			case "master_volume":
			case "crosshair_height":
				max = 1f;
				break;
			case "fps_limit":
				min = 30f;
				max = 300f;
				break;
			case "particle_opacity":
				min = 0f;
				max = 1f;
				break;
			case "crosshair_size":
				min = 0.25f;
				max = 2f;
				break;
			case "minimap_size":
				min = 0.5f;
				max = 2f;
				break;
			case "camera_distance":
				min = 0f;
				max = 5f;
				break;
			case "input_delay":
				max = 6f;
				break;
			case "auto_select_after_level":
				min = 10f;
				max = 600f;
				break;
			case "fov":
				min = 60f;
				max = 140f;
				break;
			}
		}

		private static string[] GetResolutionNames()
		{
			Resolution[] myResolutions = GetMyResolutions();
			List<string> list = new List<string>();
			for (int i = 0; i < myResolutions.Length; i++)
			{
				list.Add(string.Format("{0}x{1}", myResolutions[i].width, myResolutions[i].height));
			}
			return list.ToArray();
		}

		private static string[] GetLanguageNames()
		{
			List<Locale> locales = LocalizationSettings.AvailableLocales.Locales;
			string[] array = new string[locales.Count];
			for (int i = 0; i < locales.Count; i++)
			{
				array[i] = locales[i].Identifier.Code;
			}
			return array;
		}

		public static Resolution[] GetMyResolutions()
		{
			Resolution[] resolutions = Screen.resolutions;
			List<Resolution> list = new List<Resolution>();
			for (int i = 0; i < resolutions.Length; i++)
			{
				Resolution resolution = resolutions[i];
				bool flag = false;
				foreach (Resolution item in list)
				{
					if (resolution.width == item.width && resolution.height == item.height)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(resolution);
				}
			}
			return list.ToArray();
		}

		public static string[] GetControllers()
		{
			List<string> list = new List<string>();
			list.Add("None");
			foreach (Joystick joystick in ReInput.controllers.Joysticks)
			{
				list.Add(joystick.name);
			}
			return list.ToArray();
		}

		public static bool AreResolutionSame(Resolution r1, Resolution r2)
		{
			if (r1.width == r2.width)
			{
				return r1.height == r2.height;
			}
			return false;
		}

		private static string[] GetMonitorNames()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			// Screen.GetDisplayLayout is unsupported on WebGL; expose the browser display.
			return new string[1] { "Display 1" };
#else
			List<DisplayInfo> list = new List<DisplayInfo>();
			Screen.GetDisplayLayout(list);
			List<string> list2 = new List<string>();
			foreach (DisplayInfo item in list)
			{
				list2.Add(item.name);
			}
			return list2.ToArray();
#endif
		}

		public static string SettingNameToReadable(string s)
		{
			return char.ToUpper(s[0]).ToString() + s.Replace("_", " ").Substring(1);
		}

		public static string SettingNameToReadable(string s, CFSettings cfSettings)
		{
			string text = CheckSettingName(s);
			string tableName;
			if (cfSettings is CFGameSettings)
			{
				tableName = "SettingsGame";
			}
			else if (cfSettings is CFVideoSettings)
			{
				tableName = "SettingsVideo";
			}
			else if (cfSettings is CFControlSettings)
			{
				tableName = "SettingsControls";
			}
			else if (cfSettings is CFAudioSettings)
			{
				tableName = "SettingsAudio";
			}
			else
			{
				if (!(cfSettings is CFVisualsSettings))
				{
					return SettingNameToReadable(text);
				}
				tableName = "SettingsVisuals";
			}
			return LocalizationUtility.GetLocalizedStringReference(tableName, text).GetLocalizedString();
		}

		public static string GetSettingEnumLocalized(string settingEnumValue)
		{
			if (LocalizationUtility.HasLocalizedString("SettingEnums", settingEnumValue))
			{
				return LocalizationUtility.GetLocalizedStringReference("SettingEnums", settingEnumValue).GetLocalizedString();
			}
			string languageName = LocalizationUtility.GetLanguageName(settingEnumValue);
			if (string.IsNullOrEmpty(languageName))
			{
				return settingEnumValue;
			}
			return languageName;
		}

		public static float GetSliderIncrement(string settingName)
		{
			if (settingName == "sensitivity" || settingName == "controller_sensitivity")
			{
				return 0.01f;
			}
			return -1f;
		}
	}
}
