using System;
using System.IO;
using System.Reflection;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Steam.LeaderboardsNew
{
	public static class Sus
	{
		public static bool Check()
		{
			string reason;
			return CheckMods(out reason);
		}

		public static bool CheckMods(out string reason)
		{
			reason = null;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				if (!string.IsNullOrEmpty(assembly.GetName()?.Name))
				{
					if (assembly.GetType("BepInEx.Bootstrap.Chainloader", throwOnError: false) != null)
					{
						reason = "BepInEx (type)";
						return true;
					}
					if (assembly.GetType("MelonLoader.MelonHandler", throwOnError: false) != null || assembly.GetType("MelonLoader.MelonLogger", throwOnError: false) != null)
					{
						reason = "MelonLoader (type)";
						return true;
					}
					if (assembly.GetType("UnityExplorer.Explorer", throwOnError: false) != null)
					{
						reason = "UnityExplorer (type)";
						return true;
					}
					if (assembly.GetType("HarmonyLib.Harmony", throwOnError: false) != null || assembly.GetType("0Harmony.Harmony", throwOnError: false) != null)
					{
						reason = "Harmony (type)";
						return true;
					}
				}
			}
			string text = AppDomain.CurrentDomain.BaseDirectory ?? Application.dataPath;
			string[] array = new string[10]
			{
				Path.Combine(text, "MelonLoader"),
				Path.Combine(text, "patchers"),
				Path.Combine(text, "BepInExPack"),
				Path.Combine(text, "BepInEx"),
				Path.Combine(text, "Mods"),
				Path.Combine(text, "Plugins"),
				Path.Combine(text, "mod"),
				Path.Combine(text, "BepInEx", "core"),
				Path.Combine(text, "BepInEx", "plugins"),
				Path.Combine(text, "BepInEx", "patchers")
			};
			foreach (string text2 in array)
			{
				MyLogger.Log("Checking path: " + text2);
				if (Directory.Exists(text2))
				{
					reason = "Suspicious folder found: " + text2;
					return true;
				}
			}
			reason = null;
			return false;
		}
	}
}
