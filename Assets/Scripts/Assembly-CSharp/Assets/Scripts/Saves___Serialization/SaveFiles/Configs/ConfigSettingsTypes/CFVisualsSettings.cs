using System.Collections.Generic;
using Assets.Scripts.Settings___Saves.SaveFiles;
using Cpp2IlInjected;

namespace Assets.Scripts.Saves___Serialization.SaveFiles.Configs.ConfigSettingsTypes
{
	public class CFVisualsSettings : CFSettings
	{
		public int damage_numbers;

		public int damage_flash;

		public int low_hp_effects;

		public float particle_opacity;

		public int particle_auto_opacity;

		public int warning_color;

		public int xp_gold_hud;

		public List<SettingHeader> GetHeaders()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x222D2CB) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public CFVisualsSettings()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x222A73B) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
