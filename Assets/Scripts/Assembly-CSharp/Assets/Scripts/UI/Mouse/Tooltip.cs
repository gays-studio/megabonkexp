using System;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Localization;

namespace Assets.Scripts.UI.Mouse
{
	public static class Tooltip
	{
		private const string tooltipColor = "#ffe88a";

		private const string tooltipColorOther = "#42b9f5";

		public static string GetTooltipString(EStat stat, string color = "#ffe88a")
		{
			string text = stat.ToString();
			return "<link=\"" + text + "\"><color=" + color + ">" + EnumUtility.EnumToReadable(stat) + "</color></link>";
		}

		public static string GetTooltipString(string s, string forceColor = "")
		{
			if (forceColor == "")
			{
				forceColor = "#42b9f5";
			}
			return "<link=\"" + s + "\"><color=" + forceColor + ">" + s + "</color></link>";
		}

		public static string GetIdInfo(string keyword)
		{
			if (Enum.TryParse(typeof(EStat), keyword, out var result))
			{
				return LocalizationUtility.GetStatDesc((EStat)result);
			}
			return "???: " + keyword;
		}
	}
}
