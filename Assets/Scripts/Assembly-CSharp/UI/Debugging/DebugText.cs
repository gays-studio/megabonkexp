using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace UI.Debugging
{
	public class DebugText : MonoBehaviour
	{
		public static Dictionary<string, string> debugEntries;

		public static Dictionary<string, int> debugPriority;

		private static List<string> sortedKeys;

		private void OnGUI()
		{
		}

		public static void DebugValue(string key, string value, int priority = 0)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220454C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void SortKeysByPriority()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2204708) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static DebugText()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2204962) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
