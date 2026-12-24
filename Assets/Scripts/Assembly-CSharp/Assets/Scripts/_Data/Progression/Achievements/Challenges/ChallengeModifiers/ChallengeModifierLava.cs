using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts._Data.Progression.Achievements.Challenges.ChallengeModifiers
{
	[CreateAssetMenu(menuName = "Me/Progression/Challenge/ChallengeModifiers/Lava", order = 1)]
	public class ChallengeModifierLava : ChallengeModifier
	{
		private GameObject lavaObject;

		private Vector3 topPosition;

		private Vector3 lowPosition;

		private float riseTime;

		private float stayTop;

		private float lowerTime;

		private float stayBottom;

		private float cycleDuration;

		private float startDelay;

		private float startTime;

		public override void Init(ChallengeData challengeData)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220A660) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220A740) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnGenerationComplete()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220A7E8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x220AC45) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public ChallengeModifierLava()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x220AE4B) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
