using Cpp2IlInjected;

namespace Assets.Scripts.UI.Debug
{
	public class CommandImplementation
	{
		private static int helpAttempts;

		public static void GetSeed()
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x221938A) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		public static void SetSeedCrypt(int seed)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2219598) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void SetResetTime(float time)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2219707) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void Help()
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x22198DA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
