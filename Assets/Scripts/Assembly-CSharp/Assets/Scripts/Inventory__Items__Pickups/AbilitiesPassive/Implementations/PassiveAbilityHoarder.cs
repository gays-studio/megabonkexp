using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityHoarder : PassiveAbility
	{
		private float hoverFallSpeed;

		private float spawnIntervalStartSeconds;

		private float spawnIntervalEndSeconds;

		private float spawnIntervalIncreasePerDrop;

		private float spawnIntervalSeconds;

		private float currentTimer;

		private int accumulatedTicks;

		private int maxAccumulatedTicks;

		private float lastAccumulatedTime;

		public override void Cleanup()
		{
		}

		public override void Init()
		{
			spawnIntervalSeconds = spawnIntervalStartSeconds;
			currentTimer = spawnIntervalStartSeconds;
		}

		public override void Tick()
		{
			ChestTick();
			MovementTick();
			_ = MyPlayer.Instance == null;
		}

		private void MovementTick()
		{
			if (UiManager.Instance.pause.IsPaused() || accumulatedTicks >= maxAccumulatedTicks || !MyPlayer.Instance.playerInput.IsHoldingJump())
			{
				return;
			}
			if (MyPlayer.Instance.playerMovement.GetFallSpeed() > 0f)
			{
				Rigidbody rb = MyPlayer.Instance.playerMovement.GetRb();
				rb.AddForce(Vector3.up * rb.mass * 0.33f, ForceMode.Impulse);
				if (MyTime.time > lastAccumulatedTime)
				{
					accumulatedTicks = 0;
				}
				accumulatedTicks++;
				lastAccumulatedTime = MyTime.time;
			}
			if (MyPlayer.Instance.playerMovement.CanFloat())
			{
				Vector3 velocity = MyPlayer.Instance.playerMovement.GetRb().velocity;
				if (velocity.y < 0f - hoverFallSpeed)
				{
					velocity.y = 0f - hoverFallSpeed;
				}
				MyPlayer.Instance.playerMovement.GetRb().velocity = velocity;
			}
		}

		private void ChestTick()
		{
			if (GameManager.Instance == null || MyPlayer.Instance == null || GameManager.Instance.isCrypt || MyTime.paused || MyPlayer.Instance.IsDead() || !GameManager.Instance.IsPlaying() || ChallengesTracker.HasChallengeModifier("no_items"))
			{
				return;
			}
			currentTimer -= MyTime.fixedDeltaTime;
			if (!(currentTimer > 0f))
			{
				if (spawnIntervalSeconds < spawnIntervalEndSeconds)
				{
					spawnIntervalSeconds += spawnIntervalIncreasePerDrop;
				}
				currentTimer = spawnIntervalSeconds;
				Vector3 positionAroundPlayer = SpawnPositions.GetPositionAroundPlayer(35f);
				if (positionAroundPlayer == SpawnPositions.INVALID_POS)
				{
					MyLogger.LogError("FAILED TO FIND RANDOM POSITION ON MAP...");
				}
				else
				{
					EffectManager.Instance.SpawnChestForcePosition(EffectManager.Instance.openChestGhost, positionAroundPlayer);
				}
			}
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Hoarder;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("value1", $"{spawnIntervalStartSeconds}");
			dictionary.Add("value2", $"{spawnIntervalEndSeconds}");
			return localizedString.GetLocalizedString(dictionary);
		}

		public PassiveAbilityHoarder()
		{
			hoverFallSpeed = 12f;
			spawnIntervalStartSeconds = 60f;
			spawnIntervalEndSeconds = 120f;
			spawnIntervalIncreasePerDrop = 2.5f;
			spawnIntervalSeconds = 60f;
			maxAccumulatedTicks = 1000;
		}
	}
}
