using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeModifiers
{
	[CreateAssetMenu(menuName = "Me/Progression/Challenge/ChallengeModifiers/1 HP", order = 1)]
	public class ChallengeModifierNoDamage : ChallengeModifier
	{
		private bool hasBeenCalled;

		private bool hasBeenKilled;

		public override void Init(ChallengeData challengeData)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220AED3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220AFC3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnDamagePlayer()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x220B067) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220B194) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
