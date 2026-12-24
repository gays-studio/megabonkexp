using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.UI.HUD.Chatbox
{
	public class ChatboxUtility
	{
		private static Regex rich;

		private static int maxNameLength;

		private static string[] censoredWords;

		public static string ColorPlayerName(ulong steamId)
		{
			return steamId.ToString();
		}

		public static string SanitizePlayerName(string name)
		{
			string text = RemoveRichEmbedding(name);
			if (string.IsNullOrWhiteSpace(text))
			{
				text = $"Gamer#{UnityEngine.Random.Range(0, 9999)}";
			}
			if (text.Length > maxNameLength)
			{
				text.Truncate(maxNameLength, "");
			}
			return text;
		}

		public static string SanitizeString(string input)
		{
			return input;
		}

		public static string RemoveRichEmbedding(string text)
		{
			if (rich.IsMatch(text))
			{
				return rich.Replace(text, string.Empty);
			}
			return text;
		}

		static ChatboxUtility()
		{
			rich = new Regex("<[^>]*>");
			maxNameLength = 20;
			censoredWords = new string[17]
			{
				"cock", "cunt", "dick", "dyke", "fag", "faggot", "fagg", "fuck", "homo", "jizz",
				"nigger", "n1gger", "nlgger", "nigg3r", "nigga", "n1gga", "queer"
			};
		}
	}
}
