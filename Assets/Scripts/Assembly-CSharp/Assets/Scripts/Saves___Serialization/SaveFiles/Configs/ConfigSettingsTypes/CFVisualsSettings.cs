using System.Collections.Generic;
using Assets.Scripts.Settings___Saves.SaveFiles;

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
			return new List<SettingHeader>
			{
				new SettingHeader(0, "VISUALS"),
				new SettingHeader(6, "ADVANCED")
			};
		}

		public CFVisualsSettings()
		{
			damage_numbers = 1;
			damage_flash = 1;
			low_hp_effects = 1;
			particle_opacity = 1f;
			particle_auto_opacity = 1;
			xp_gold_hud = 1;
		}
	}
}
