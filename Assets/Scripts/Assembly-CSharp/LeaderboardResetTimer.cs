using System;
using TMPro;
using UnityEngine;

public class LeaderboardResetTimer : MonoBehaviour
{
	public TextMeshProUGUI countdownText;

	private void Update()
	{
		DateTime utcNow = DateTime.UtcNow;
		TimeSpan timeSpan = GetNextResetUtc(utcNow) - utcNow;
		if (timeSpan.TotalSeconds < 0.0)
		{
			timeSpan = TimeSpan.Zero;
		}
		string text = $"{(int)timeSpan.TotalHours}:{timeSpan.Minutes:D2}:<size=90%>{timeSpan.Seconds:D2}</size>";
		countdownText.text = "<size=90%>Reset</size>\n" + text;
	}

	private DateTime GetNextResetUtc(DateTime currentUtc)
	{
		int num = (7 - (int)currentUtc.DayOfWeek) % 7;
		DateTime dateTime = currentUtc.Date.AddDays(num).AddHours(20.0);
		if (currentUtc >= dateTime)
		{
			dateTime = dateTime.AddDays(7.0);
		}
		return dateTime;
	}
}
