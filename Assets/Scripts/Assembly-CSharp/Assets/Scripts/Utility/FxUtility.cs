using System.Collections.Generic;
using Cpp2IlInjected;

namespace Assets.Scripts.Utility
{
	public static class FxUtility
	{
		public static Dictionary<EWeapon, float> weaponCooldowns;

		public static Dictionary<EWeapon, float> muzzleCooldowns;

		public static void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220B6BC) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220B79C) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static void OnRunStarted()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220B866) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		static FxUtility()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220B946) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
