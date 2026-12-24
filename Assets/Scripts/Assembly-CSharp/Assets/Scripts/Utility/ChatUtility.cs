using System.Text.RegularExpressions;
using Cpp2IlInjected;

namespace Assets.Scripts.Utility
{
	public static class ChatUtility
	{
		private static Regex richRegex;

		private static int maxNameLength;

		public static string SanitizePlayerName(string name)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x220B315) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static string SanitizeString(string input)
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x220B54E) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}

		public static string RemoveRichEmbedding(string text)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220B451) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static ChatUtility()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220B5E2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
