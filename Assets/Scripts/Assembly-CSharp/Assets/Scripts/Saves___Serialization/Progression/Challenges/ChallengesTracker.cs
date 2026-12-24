using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.ShopItems;
using UnityEngine;

namespace Assets.Scripts.Saves___Serialization.Progression.Challenges
{
	public class ChallengesTracker
	{
		public const string MODIFIER_NO_MOVEMENT = "no_movement";

		public const string MODIFIER_NO_ITEMS = "no_items";

		public const string MODIFIER_NO_WEAPONS = "no_weapons";

		public const string MODIFIER_INVERTED_CONTROLS = "inverted_controls";

		public const string MODIFIER_BLIND = "blind";

		public const string MODIFIER_SPEEDRUN = "speedrun";

		public const string MODIFIER_CRYPT = "crypt";

		public const string MODIFIER_MINIMALIST = "minimalist";

		public const string MODIFIER_NO_XP = "no_xp";

		private static ChallengeWinCondition winCondition;

		public static ChallengeModifier[] challengeModifiers;

		private static HashSet<string> modifierNames;

		public const float silverAddPerChallenge = 0.01f;

		private static bool victory;

		public static Action<ChallengeData> A_ChallengeCompleted;

		public static void Init()
		{
			MapController.A_NewRunStarted = (Action)Delegate.Combine(MapController.A_NewRunStarted, new Action(OnNewRunStarted));
			GameManager.A_GameOver = (Action)Delegate.Combine(GameManager.A_GameOver, new Action(OnGameOver));
			MyPlayer.A_PlayerInventoryInitialized = (Action<PlayerInventory>)Delegate.Combine(MyPlayer.A_PlayerInventoryInitialized, new Action<PlayerInventory>(OnInventoryInitialized));
			EnemyManager.A_StageBossDied = (Action)Delegate.Combine(EnemyManager.A_StageBossDied, new Action(OnStagebossDefeated));
		}

		public static void Cleanup()
		{
			MapController.A_NewRunStarted = (Action)Delegate.Remove(MapController.A_NewRunStarted, new Action(OnNewRunStarted));
			GameManager.A_GameOver = (Action)Delegate.Remove(GameManager.A_GameOver, new Action(OnGameOver));
			MyPlayer.A_PlayerInventoryInitialized = (Action<PlayerInventory>)Delegate.Remove(MyPlayer.A_PlayerInventoryInitialized, new Action<PlayerInventory>(OnInventoryInitialized));
			EnemyManager.A_StageBossDied = (Action)Delegate.Remove(EnemyManager.A_StageBossDied, new Action(OnStagebossDefeated));
			CleanupChallengeModifiers();
		}

		private static void OnNewRunStarted()
		{
			victory = false;
			modifierNames.Clear();
			CleanupChallengeModifiers();
			if (MapController.runConfig.challenge == null)
			{
				return;
			}
			challengeModifiers = new ChallengeModifier[MapController.runConfig.challenge.challengeModifiers.Length];
			for (int i = 0; i < challengeModifiers.Length; i++)
			{
				challengeModifiers[i] = UnityEngine.Object.Instantiate(MapController.runConfig.challenge.challengeModifiers[i]);
				challengeModifiers[i].Init(MapController.runConfig.challenge);
				modifierNames.Add(challengeModifiers[i].internalName);
			}
			if (MapController.runConfig.challenge.winCondition == null)
			{
				throw new Exception("Challenge [" + MapController.runConfig.challenge.GetDisplayName() + "] is missing a win condition...");
			}
			winCondition = UnityEngine.Object.Instantiate(MapController.runConfig.challenge.winCondition);
			winCondition.Init(MapController.runConfig.challenge);
		}

		public static ChallengeData GetCurrentChallenge()
		{
			if (MapController.runConfig == null)
			{
				return null;
			}
			return MapController.runConfig.challenge;
		}

		public static void Tick()
		{
			if (challengeModifiers == null || challengeModifiers.Length == 0)
			{
				return;
			}
			ChallengeModifier[] array = challengeModifiers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Tick();
			}
		}

		private static void CleanupChallengeModifiers()
		{
			if (challengeModifiers != null)
			{
				ChallengeModifier[] array = challengeModifiers;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Cleanup();
				}
				challengeModifiers = null;
			}
			if (winCondition != null)
			{
				winCondition.Cleanup();
				winCondition = null;
			}
		}

		public static void CompleteChallenge()
		{
			if (!(MapController.runConfig.challenge == null))
			{
				MyAchievements.TryUnlock(MapController.runConfig.challenge.internalName);
				A_ChallengeCompleted?.Invoke(MapController.runConfig.challenge);
			}
		}

		public static bool HasChallengeModifier(string internalName)
		{
			return modifierNames.Contains(internalName);
		}

		public static List<string> GetChallengeModifiers()
		{
			return modifierNames.ToList();
		}

		private static void OnInventoryInitialized(PlayerInventory pinv)
		{
			if (!MapController.IsFirstStage())
			{
				return;
			}
			if ((int)MyStats.GetStat(EMyStat.challengesCompleted.ToString()) > 0)
			{
				pinv.statInventory.ChangeStat(new StatModifier
				{
					stat = EStat.SilverIncreaseMultiplier,
					modification = (float)(int)MyStats.GetStat(EMyStat.challengesCompleted.ToString()) * 0.01f,
					modifyType = EStatModifyType.Addition
				}, permanent: true, 0f, addToShrineLog: true);
			}
			if (Mathf.Abs(MapController.runConfig.GetSilverMultiplier() - 1f) > 0.001f)
			{
				pinv.statInventory.ChangeStat(new StatModifier
				{
					stat = EStat.SilverIncreaseMultiplier,
					modification = MapController.runConfig.GetSilverMultiplier(),
					modifyType = EStatModifyType.Multiplication
				}, permanent: true, 0f, addToShrineLog: true);
			}
			if (DataManager.Instance.GetShopItemData(EShopItem.Silver).GetLevel() > 0)
			{
				pinv.statInventory.ChangeStat(new StatModifier
				{
					stat = EStat.SilverIncreaseMultiplier,
					modification = (float)DataManager.Instance.GetShopItemData(EShopItem.Silver).GetLevel() * (DataManager.Instance.GetShopItemData(EShopItem.Silver).value / 100f),
					modifyType = EStatModifyType.Addition
				}, permanent: true, 0f, addToShrineLog: true);
			}
			if (challengeModifiers == null)
			{
				return;
			}
			ChallengeModifier[] array = challengeModifiers;
			foreach (ChallengeModifier challengeModifier in array)
			{
				StatModifier[] statModifiers = challengeModifier.statModifiers;
				foreach (StatModifier stat in statModifiers)
				{
					MyPlayer.Instance.inventory.statInventory.ChangeStat(stat, permanent: true, 0f, addToShrineLog: false);
				}
				challengeModifier.OnStatsApplied();
			}
		}

		public static bool HasChallenge()
		{
			if (MapController.runConfig.challenge == null)
			{
				return false;
			}
			if (challengeModifiers != null)
			{
				return challengeModifiers.Length != 0;
			}
			return false;
		}

		private static void OnGameOver()
		{
			MapData currentMap = MapController.currentMap;
			ECharacter character = MyPlayer.Instance.character;
			SaveManager.Instance.progression.menuMeta.GetMapProgress(currentMap.eMap).OnRunFinished(character, victory, MapController.runConfig.mapTierIndex);
		}

		private static void OnStagebossDefeated()
		{
			if (MapController.IsTierFinalStage())
			{
				victory = true;
				if (!HasChallenge() && MapController.IsFinalBossStage())
				{
					Mathf.RoundToInt(MyTime.runTimer * 1000f);
				}
				SaveManager.Instance.progression.menuMeta.GetMapProgress(MapController.currentMap.eMap).SetCompletedTime(MyTime.runTimer);
			}
		}

		static ChallengesTracker()
		{
			modifierNames = new HashSet<string>();
			victory = false;
		}
	}
}
