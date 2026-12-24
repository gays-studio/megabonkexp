using System;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
	public class WeaponInventory
	{
		private bool isMaxed;

		private bool hasAimableWeapon;

		public Dictionary<EWeapon, WeaponBase> weapons;

		public static Action<WeaponBase> A_WeaponAdded;

		public static Action<WeaponBase> A_WeaponRemoved;

		public static Action<WeaponBase> A_WeaponToggled;

		public void AddWeapon(WeaponData weaponData, List<StatModifier> upgradeOffer)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2269294) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public void ToggleWeapon(EWeapon eWeapon, bool enable)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226960F) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private void RemoveWeapon()
		{
		}

		public void Tick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226972D) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public int GetNumWeapons()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225B604) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public int GetWeaponLevel(EWeapon eWeapon)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2269875) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private void CheckMaxed()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22694A7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool IsMaxLevel(EWeapon eWeapon)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22698F6) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public bool IsMaxed()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2269A02) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public bool HasAimableWeapon()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2269B33) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public void Cleanup()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2269BBD) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public WeaponInventory()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2269D09) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
