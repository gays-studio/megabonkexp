using System;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.Utility
{
	public static class ChatUtility
	{
		private static Regex richRegex = new Regex("<[^>]*>");

		private static int maxNameLength = 12;

		public static string SanitizePlayerName(string name)
		{
			string text = SanitizeString(RemoveRichEmbedding(name));
			if (string.IsNullOrWhiteSpace(text))
			{
				text = $"Player#{UnityEngine.Random.Range(0, 9999)}";
			}
			if (text.Length > maxNameLength)
			{
				text.Truncate(maxNameLength, "");
			}
			return text;
		}

		public static string SanitizeString(string input)
		{
			char[] separator = new char[4] { '\t', '\r', '\n', '<' };
			return string.Concat(input.Split(separator, StringSplitOptions.None));
		}

		public static string RemoveRichEmbedding(string text)
		{
			if (richRegex.IsMatch(text))
			{
				return richRegex.Replace(text, string.Empty);
			}
			return text;
		}
	}
}
