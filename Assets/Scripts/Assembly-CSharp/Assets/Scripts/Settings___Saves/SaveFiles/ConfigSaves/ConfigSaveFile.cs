using System;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSettingsTypes;

namespace Assets.Scripts.Settings___Saves.SaveFiles.ConfigSaves
{
	[Serializable]
	public class ConfigSaveFile
	{
		public int settingsVersion;

		public bool hasSelectedLanguage;

		public CFGameSettings cfGameSettings;

		public CFVideoSettings cfVideoSettings;

		public CFAudioSettings cfAudioSettings;

		public CFControlSettings cfControlSettings;

		public CFVisualsSettings cfVisualsSettings;

		public CFOtherSettings cfOtherSettings;

		public ConfigSettingsExtra otherSettings;

		public Preferences preferences;

		public void Init()
		{
			preferences.Init();
		}

		public ConfigSaveFile()
		{
			settingsVersion = 2;
			cfGameSettings = new CFGameSettings();
			cfVideoSettings = new CFVideoSettings();
			cfAudioSettings = new CFAudioSettings();
			cfControlSettings = new CFControlSettings();
			cfVisualsSettings = new CFVisualsSettings();
			cfOtherSettings = new CFOtherSettings();
			otherSettings = new ConfigSettingsExtra();
			preferences = new Preferences();
		}
	}
}
