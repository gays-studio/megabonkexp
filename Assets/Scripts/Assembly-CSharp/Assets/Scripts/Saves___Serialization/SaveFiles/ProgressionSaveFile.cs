using System;
using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts._Data.ShopItems;
using Cpp2IlInjected;

namespace Assets.Scripts.Saves___Serialization.SaveFiles
{
	[Serializable]
	public class ProgressionSaveFile
	{
		public int gold;

		public int silver;

		public Dictionary<EShopItem, int> shopItems;

		public Dictionary<ECharacter, CharacterProgression> characterProgression;

		public HashSet<string> achievements;

		public HashSet<string> claimedAchievements;

		public HashSet<string> purchases;

		public HashSet<string> inactivated;

		public bool hasNewQuestDone;

		public MenuMeta menuMeta;

		public HashSet<string> newUnlockables;

		public HashSet<string> newShopItems;

		public HashSet<string> newMaps;

		public static Action<int> A_SilverChanged;

		public static Action<MyAchievement> A_AchievementClaimed;

		public static Action<UnlockableBase> A_UnlockablePurchased;

		public void Init()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222A959) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x222AFA1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void CompleteAchievement(MyAchievement achievement)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222B0AD) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool PurchaseUnlockable(UnlockableBase unlockable)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222B2D4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool HasUnclaimedQuests()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222B597) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool PurchaseShopItem(ShopItemData shopItemData)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222B5F5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool RefundShopItem(ShopItemData shopItemData)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222B6F6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void AddSilver(int change)
		{
			throw new AnalysisFailedException("An action of type SubtractRegFromRegAction at (0x222B7BF) is corrupt (Missing an argument) and cannot be created as IL.");
		}

		public void RemoveSilver(int change)
		{
		}

		public void ClaimAchievement(MyAchievement achievement)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222BCF5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool HasShopItem(EShopItem eShopItem)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222BDD9) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public int GetShopItemLevel(EShopItem eShopItem)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222BE2F) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private void OnGameOver()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222BE6D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public CharacterProgression GetCharacterProgression(ECharacter character)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222C0B3) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public ProgressionSaveFile()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x222C33A) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
