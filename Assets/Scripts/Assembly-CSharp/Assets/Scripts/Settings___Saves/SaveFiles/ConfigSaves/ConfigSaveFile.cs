using System;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs;
using Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes;
using Assets.Scripts.Settings___Saves.SaveFiles.ConfigSettingsTypes;
using Cpp2IlInjected;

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
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2229CD8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public ConfigSaveFile()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x222A547) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
