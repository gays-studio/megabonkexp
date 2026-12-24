using System.Collections.Generic;

namespace Assets.Scripts.Settings___Saves.SaveFiles
{
	public class CFVideoSettings : CFSettings
	{
		public int resolution;

		public int target_monitor;

		public int fullscreen_mode;

		public int vsync;

		public float fps_limit;

		public float fov;

		public float camera_distance;

		public int grass_quality;

		public int shadow_quality;

		public int shadow_resolution;

		public int anti_aliasing;

		public int soft_particles;

		public int bloom;

		public int motion_blur;

		public int ambient_occlusion;

		public List<SettingHeader> GetHeaders()
		{
			return new List<SettingHeader>
			{
				new SettingHeader(0, "SCREEN"),
				new SettingHeader(7, "GRAPHICS")
			};
		}

		public CFVideoSettings()
		{
			resolution = -1;
			fullscreen_mode = 1;
			vsync = 1;
			fps_limit = 144f;
			fov = 85f;
			grass_quality = 1;
			shadow_quality = 1;
			soft_particles = 1;
			bloom = 1;
			ambient_occlusion = 1;
		}
	}
}
