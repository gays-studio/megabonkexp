using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeWinConditions
{
	[CreateAssetMenu(menuName = "Me/Progression/Challenge/Win Conditions/Escape First Crypt", order = 1)]
	public class ChallengeWinConditionEscapeFirstCrypt : ChallengeWinCondition
	{
		private ChallengeData challengeData;

		public override void Init(ChallengeData challengeData)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2209635) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2209742) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnCryptCompleted(float time)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22097F8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
