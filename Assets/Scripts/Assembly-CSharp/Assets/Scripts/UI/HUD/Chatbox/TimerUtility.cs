using System;

namespace Assets.Scripts.UI.HUD.Chatbox
{
	public class TimerUtility
	{
		public static string TimerToString(float time)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(time);
			return string.Format("{0}:{1:D2}<size=75%>.{2:00}</size>", timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds / 10);
		}
	}
}
