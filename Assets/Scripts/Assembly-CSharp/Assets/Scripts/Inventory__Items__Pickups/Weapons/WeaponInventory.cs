using System;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
	public class WeaponInventory
	{
		private bool isMaxed;

		private bool hasAimableWeapon;

		public Dictionary<EWeapon, WeaponBase> weapons = new Dictionary<EWeapon, WeaponBase>();

		public static Action<WeaponBase> A_WeaponAdded;

		public static Action<WeaponBase> A_WeaponRemoved;

		public static Action<WeaponBase> A_WeaponToggled;

		public void AddWeapon(WeaponData weaponData, List<StatModifier> upgradeOffer)
		{
			if (ChallengesTracker.HasChallengeModifier("no_weapons") || weaponData == null)
			{
				return;
			}
			if (weapons.ContainsKey(weaponData.eWeapon))
			{
				weapons[weaponData.eWeapon].Upgrade(upgradeOffer);
			}
			else
			{
				WeaponBase value = new WeaponBase(DataManager.Instance.GetWeapon(weaponData.eWeapon));
				weapons.Add(weaponData.eWeapon, value);
			}
			CheckMaxed();
			if (weaponData.hasCrosshair)
			{
				hasAimableWeapon = true;
			}
			A_WeaponAdded?.Invoke(weapons[weaponData.eWeapon]);
		}

		public void ToggleWeapon(EWeapon eWeapon, bool enable)
		{
			if (weapons.ContainsKey(eWeapon))
			{
				if (enable)
				{
					weapons[eWeapon].Enable();
				}
				else
				{
					weapons[eWeapon].Disable();
				}
				A_WeaponToggled?.Invoke(weapons[eWeapon]);
			}
		}

		private void RemoveWeapon()
		{
		}

		public void Tick()
		{
			foreach (WeaponBase value in weapons.Values)
			{
				value.Use();
			}
		}

		public int GetNumWeapons()
		{
			return weapons.Count;
		}

		public int GetWeaponLevel(EWeapon eWeapon)
		{
			if (!weapons.ContainsKey(eWeapon))
			{
				return 0;
			}
			return weapons[eWeapon].level;
		}

		private void CheckMaxed()
		{
			foreach (KeyValuePair<EWeapon, WeaponBase> weapon in weapons)
			{
				if (!IsMaxLevel(weapon.Key))
				{
					isMaxed = false;
					return;
				}
			}
			isMaxed = true;
		}

		private bool IsMaxLevel(EWeapon eWeapon)
		{
			if (weapons.ContainsKey(eWeapon))
			{
				return weapons[eWeapon].level >= weapons[eWeapon].weaponData.GetMaxLevel();
			}
			return false;
		}

		public bool IsMaxed()
		{
			if (GetNumWeapons() < InventoryUtility.GetNumAvailableWeaponSlots())
			{
				return false;
			}
			foreach (KeyValuePair<EWeapon, WeaponBase> weapon in weapons)
			{
				if (!IsMaxLevel(weapon.Key))
				{
					return false;
				}
			}
			return true;
		}

		public bool HasAimableWeapon()
		{
			return hasAimableWeapon;
		}

		public void Cleanup()
		{
			foreach (WeaponBase value in weapons.Values)
			{
				value.Cleanup();
			}
		}

		public WeaponInventory()
		{
		}
	}
}
