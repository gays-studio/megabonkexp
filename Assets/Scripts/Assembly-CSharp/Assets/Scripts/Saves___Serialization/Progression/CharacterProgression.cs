using Cpp2IlInjected;

namespace Assets.Scripts.Saves___Serialization.Progression
{
	public class CharacterProgression
	{
		public int xp;

		public int numRuns;

		private float xpModifier;

		public void OnRunFinished(int xp)
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x222C140) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public int GetRank()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222C29F) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public bool HasStar()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222D46F) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public CharacterProgression()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x222C2B0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
