using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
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
			PlayerHealth.A_DamagePlayerCalled += OnDamagePlayer;
		}

		public override void Cleanup()
		{
			PlayerHealth.A_DamagePlayerCalled -= OnDamagePlayer;
		}

		private void OnDamagePlayer()
		{
			if (!hasBeenCalled && !MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.Shield) && !MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.TimeFreeze) && !MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.Invulnerability))
			{
				hasBeenCalled = true;
			}
		}

		public override void Tick()
		{
			if (hasBeenCalled && !hasBeenKilled)
			{
				MyPlayer.Instance.inventory.playerHealth.KillPlayer();
			}
		}
	}
}
