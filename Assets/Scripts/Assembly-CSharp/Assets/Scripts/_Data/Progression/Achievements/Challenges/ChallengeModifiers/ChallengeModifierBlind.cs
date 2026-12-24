using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeModifiers
{
	[CreateAssetMenu(menuName = "Me/Progression/Challenge/ChallengeModifiers/Blind", order = 1)]
	public class ChallengeModifierBlind : ChallengeModifier
	{
		public override void Init(ChallengeData challengeData)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220A0B0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220A190) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnGenerationComplete()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220A231) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
