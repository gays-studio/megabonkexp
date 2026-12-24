using System.Collections.Generic;
using System.Linq;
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
			if (debugEntries.ContainsKey(key))
			{
				debugEntries[key] = value;
				debugPriority[key] = priority;
			}
			else
			{
				debugEntries.Add(key, value);
				debugPriority.Add(key, priority);
			}
			SortKeysByPriority();
		}

		private static void SortKeysByPriority()
		{
			sortedKeys = debugEntries.Keys.OrderBy((string key) => (!debugPriority.ContainsKey(key)) ? int.MaxValue : debugPriority[key]).ToList();
		}

		static DebugText()
		{
			debugEntries = new Dictionary<string, string>();
			debugPriority = new Dictionary<string, int>();
			sortedKeys = new List<string>();
		}
	}
}
