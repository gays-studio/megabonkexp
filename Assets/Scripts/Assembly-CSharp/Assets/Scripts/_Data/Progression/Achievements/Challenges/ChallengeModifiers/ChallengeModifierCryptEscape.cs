using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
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
			this.challengeData = challengeData;
			timeLimit = challengeData.targetValue;
		}

		public override void Cleanup()
		{
		}

		public override void Tick()
		{
			if (!(GameManager.Instance == null) && GameManager.Instance.cryptIndex == 0 && MyTime.cryptTimer >= timeLimit)
			{
				MyPlayer.Instance.inventory.playerHealth.KillPlayer();
			}
		}
	}
}
