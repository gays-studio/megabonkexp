using System.Reflection;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Settings___Saves.SaveFiles
{
	public static class ConfigSettingsUtility
	{
		public static SettingType GetSettingType(FieldInfo field)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2227A6F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static string CheckSettingName(string settingName)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2227CC2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static string GetSettingDescription(string settingName)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2227D63) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static string[] GetSettingValues(string settingName)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2227FD0) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static bool GetSliderWholeNumbers(string settingName)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2228F3B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static void GetSliderRange(string settingName, out float min, out float max)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22290E5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private static string[] GetResolutionNames()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2228557) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private static string[] GetLanguageNames()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22283CB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static Resolution[] GetMyResolutions()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222949A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static string[] GetControllers()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2228A8D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static bool AreResolutionSame(Resolution r1, Resolution r2)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2229773) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private static string[] GetMonitorNames()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22287F6) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static string SettingNameToReadable(string s)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2227DBD) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static string SettingNameToReadable(string s, CFSettings cfSettings)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2229878) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static string GetSettingEnumLocalized(string settingEnumValue)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2229A80) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public static float GetSliderIncrement(string settingName)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2229B1B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}
	}
}
