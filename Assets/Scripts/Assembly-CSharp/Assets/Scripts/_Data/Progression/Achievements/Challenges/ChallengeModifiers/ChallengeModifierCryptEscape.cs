using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeModifiers
{
	[CreateAssetMenu(menuName = "Me/Progression/Challenge/ChallengeModifiers/Crypt", order = 1)]
	public class ChallengeModifierCryptEscape : ChallengeModifier
	{
		private ChallengeData challengeData;

		private float timeLimit;

		public override void Init(ChallengeData challengeData)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x220A40A) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x220A4CB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}
	}
}
