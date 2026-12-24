using System.Collections.Generic;
using Cpp2IlInjected;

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
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22278AA) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public CFVideoSettings()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22279E0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
