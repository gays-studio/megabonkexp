using Cpp2IlInjected;

namespace Assets.Scripts.Steam
{
	public class Leaderboards
	{
		public static int numMaxDeatils;

		public static void UploadScore(int score)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221ECD6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static int[] GetWeapons()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2220281) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private static int[] GetTomes()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22204D0) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static ECharacter GetCharacter(int[] details)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x221EA9B) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private static bool IsLegitCharacter(int[] details)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22206D6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool CanShowScore(ulong steamid, int score, int[] leaderboardDetails, out string s)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x220FBD5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static string GetSecretKey()
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x2220AC8) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}

		private static int[] GenerateScoreHash(int score)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22207B5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private static int[] GenerateScoreHashNew(int score, ulong steamid)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x221FEC5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}
	}
}
