using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts._Data.ShopItems;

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
			foreach (EShopItem value in Enum.GetValues(typeof(EShopItem)))
			{
				if (!shopItems.ContainsKey(value))
				{
					shopItems.Add(value, 0);
				}
			}
			if (claimedAchievements == null)
			{
				claimedAchievements = new HashSet<string>();
			}
			if (purchases == null)
			{
				purchases = new HashSet<string>();
			}
			if (achievements == null)
			{
				achievements = new HashSet<string>();
			}
			if (inactivated == null)
			{
				inactivated = new HashSet<string>();
			}
			if (characterProgression == null)
			{
				characterProgression = new Dictionary<ECharacter, CharacterProgression>();
			}
			if (gold < 0)
			{
				gold = 0;
			}
			GameManager.A_GameOver = (Action)Delegate.Combine(GameManager.A_GameOver, new Action(OnGameOver));
		}

		public void OnDestroy()
		{
			GameManager.A_GameOver = (Action)Delegate.Remove(GameManager.A_GameOver, new Action(OnGameOver));
		}

		public void CompleteAchievement(MyAchievement achievement)
		{
			if (achievement.unlockable != null)
			{
				UnlockableBase unlockable = achievement.unlockable;
				if (unlockable is ShopItemData)
				{
					newShopItems.Add(unlockable.GetInternalName());
				}
				else if (unlockable is MapData)
				{
					newMaps.Add(unlockable.GetInternalName());
				}
				else if (unlockable is CharacterData || unlockable is WeaponData || unlockable is TomeData || unlockable is ItemData || unlockable is HatData)
				{
					newUnlockables.Add(unlockable.GetInternalName());
				}
			}
			hasNewQuestDone = true;
			achievements.Add(achievement.internalName);
		}

		public bool PurchaseUnlockable(UnlockableBase unlockable)
		{
			if (!unlockable.CanBuy())
			{
				return false;
			}
			if (purchases.Contains(unlockable.GetInternalName()))
			{
				return false;
			}
			RemoveSilver(unlockable.GetPrice());
			purchases.Add(unlockable.GetInternalName());
			A_UnlockablePurchased?.Invoke(unlockable);
			return true;
		}

		public bool HasUnclaimedQuests()
		{
			return claimedAchievements.Count != achievements.Count;
		}

		public bool PurchaseShopItem(ShopItemData shopItemData)
		{
			if (!shopItemData.CanBuy())
			{
				return false;
			}
			RemoveSilver(shopItemData.GetPrice());
			shopItems[shopItemData.eShopItem]++;
			return true;
		}

		public bool RefundShopItem(ShopItemData shopItemData)
		{
			if (!shopItemData.CanRefund())
			{
				return false;
			}
			AddSilver(shopItemData.GetRefundPrice());
			shopItems[shopItemData.eShopItem]--;
			return true;
		}

		public void AddSilver(int change)
		{
			if (silver > int.MaxValue - change)
			{
				silver = int.MaxValue;
			}
			else
			{
				silver += change;
			}
			A_SilverChanged?.Invoke(change);
			MyStats.SetValueForce(EMyStat.silver.ToString(), silver);
		}

		public void RemoveSilver(int change)
		{
			silver -= change;
			A_SilverChanged?.Invoke(-change);
		}

		public void ClaimAchievement(MyAchievement achievement)
		{
			claimedAchievements.Add(achievement.internalName);
			AddSilver(achievement.GetSilverReward());
			A_AchievementClaimed?.Invoke(achievement);
		}

		public bool HasShopItem(EShopItem eShopItem)
		{
			return shopItems[eShopItem] > 0;
		}

		public int GetShopItemLevel(EShopItem eShopItem)
		{
			return shopItems[eShopItem];
		}

		private void OnGameOver()
		{
			int xp = MyPlayer.Instance.inventory.playerXp.xp;
			GetCharacterProgression(MyPlayer.Instance.character).OnRunFinished(xp);
			MyStats.SetValueForce(MyPlayer.Instance.character.ToString().ToLower() + "Rank", GetCharacterProgression(MyPlayer.Instance.character).GetRank());
		}

		public CharacterProgression GetCharacterProgression(ECharacter character)
		{
			if (!characterProgression.ContainsKey(character))
			{
				characterProgression.Add(character, new CharacterProgression());
			}
			return characterProgression[character];
		}

		public ProgressionSaveFile()
		{
			shopItems = new Dictionary<EShopItem, int>();
			characterProgression = new Dictionary<ECharacter, CharacterProgression>();
			achievements = new HashSet<string>();
			claimedAchievements = new HashSet<string>();
			purchases = new HashSet<string>();
			inactivated = new HashSet<string>();
			menuMeta = new MenuMeta();
			newUnlockables = new HashSet<string>();
			newShopItems = new HashSet<string>();
			newMaps = new HashSet<string>();
		}
	}
}
