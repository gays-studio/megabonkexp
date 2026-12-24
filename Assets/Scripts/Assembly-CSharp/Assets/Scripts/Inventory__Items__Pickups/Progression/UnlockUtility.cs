using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts._Data.Tomes;

namespace Assets.Scripts.Inventory__Items__Pickups.Progression
{
	public class UnlockUtility
	{
		public const float UNLOCKABLE_PRICE_MULTIPLIER = 1.75f;

		public static HashSet<TomeData> GetAvailableTomes()
		{
			HashSet<TomeData> hashSet = new HashSet<TomeData>();
			foreach (TomeData allTome in DataManager.Instance.GetAllTomes())
			{
				if (MyAchievements.IsAvailable(allTome))
				{
					hashSet.Add(allTome);
				}
			}
			foreach (ETome key in MyPlayer.Instance.inventory.tomeInventory.tomeLevels.Keys)
			{
				hashSet.Add(DataManager.Instance.GetTome(key));
			}
			foreach (UnlockableBase banishedUpgradable in RunUnlockables.banishedUpgradables)
			{
				if (hashSet.Contains(banishedUpgradable))
				{
					hashSet.Remove(banishedUpgradable as TomeData);
				}
			}
			return hashSet;
		}

		public static List<WeaponData> GetAvailableWeapons()
		{
			if (ChallengesTracker.HasChallengeModifier("no_weapons"))
			{
				return new List<WeaponData>();
			}
			HashSet<WeaponData> hashSet = new HashSet<WeaponData>();
			foreach (WeaponData allWeapon in DataManager.Instance.GetAllWeapons())
			{
				if (MyAchievements.IsAvailable(allWeapon))
				{
					hashSet.Add(allWeapon);
				}
			}
			foreach (WeaponBase value in MyPlayer.Instance.inventory.weaponInventory.weapons.Values)
			{
				hashSet.Add(value.weaponData);
			}
			foreach (UnlockableBase banishedUpgradable in RunUnlockables.banishedUpgradables)
			{
				if (hashSet.Contains(banishedUpgradable))
				{
					hashSet.Remove(banishedUpgradable as WeaponData);
				}
			}
			return hashSet.ToList();
		}
	}
}
