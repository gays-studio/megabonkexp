using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Utility
{
	public static class MyLogger
	{
		public static void Log(string s, GameObject context = null)
		{
		}

		public static void LogInBuild(string s, GameObject context = null)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x220D952) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public static void LogError(string s, GameObject context = null)
		{
		}

		public static void LogErrorInBuild(string s, GameObject context = null)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x220DA02) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}
	}
}
