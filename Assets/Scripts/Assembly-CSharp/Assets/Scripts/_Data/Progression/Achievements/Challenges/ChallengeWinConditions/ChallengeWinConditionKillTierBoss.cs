using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeWinConditions
{
	[CreateAssetMenu(menuName = "Me/Progression/Challenge/Win Conditions/Kill Tier Boss", order = 1)]
	public class ChallengeWinConditionKillTierBoss : ChallengeWinCondition
	{
		public override void Init(ChallengeData challengeData)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22098C3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2209B73) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnStageBossDied(bool didPortalOpen)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2209DAE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnGhostBossDied()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2209E1E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
