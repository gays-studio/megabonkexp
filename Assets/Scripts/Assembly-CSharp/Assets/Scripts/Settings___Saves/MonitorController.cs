using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Settings___Saves
{
	public static class MonitorController
	{
		public static void UseMonitor(DisplayInfo display)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			return;
#else
			Vector2Int position = new Vector2Int(0, 0);
			if (Screen.fullScreenMode != FullScreenMode.Windowed)
			{
				position.x = display.width / 2;
				position.y = display.height / 2;
			}
			Screen.MoveMainWindowTo(in display, position);
#endif
		}

		public static int GetCurrentDisplayIndex()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			// Browser builds only have a single display and no GetDisplayLayout support.
			return 0;
#else
			List<DisplayInfo> list = new List<DisplayInfo>();
			Screen.GetDisplayLayout(list);
			return list.IndexOf(Screen.mainWindowDisplayInfo);
#endif
		}
	}
}
