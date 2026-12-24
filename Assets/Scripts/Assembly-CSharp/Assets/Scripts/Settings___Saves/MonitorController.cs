using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Settings___Saves
{
	public static class MonitorController
	{
		public static void UseMonitor(DisplayInfo display)
		{
			Vector2Int position = new Vector2Int(0, 0);
			if (Screen.fullScreenMode != FullScreenMode.Windowed)
			{
				position.x = display.width / 2;
				position.y = display.height / 2;
			}
			Screen.MoveMainWindowTo(in display, position);
		}

		public static int GetCurrentDisplayIndex()
		{
			List<DisplayInfo> list = new List<DisplayInfo>();
			Screen.GetDisplayLayout(list);
			return list.IndexOf(Screen.mainWindowDisplayInfo);
		}
	}
}
