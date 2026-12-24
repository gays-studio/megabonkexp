using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
	public class WeaponBase
	{
		private float usedWeaponAtTime;

		public WeaponData weaponData;

		public int level;

		private Dictionary<EStat, float> weaponStats;

		private List<List<StatModifier>> upgrades;

		private WeaponPassive passive;

		public static Action<EStat, EWeapon> A_WeaponStatUpdate;

		public bool enabled
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2267F73) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public WeaponBase(WeaponData data)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2267247) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void Cleanup()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2267F57) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void Disable()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2267F90) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void Enable()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2267FA0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void Use()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2267FE8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void Upgrade(List<StatModifier> upgradeOffer)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22683BC) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void UpdateStat(EStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22676E3) is corrupt (Mismatched instance parameter. Expecting an instance of WeaponData, actually {'this' (function parameter, type Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponBase)}) and cannot be created as IL.");
		}

		public float GetTestUpdateStat(EStat stat, StatModifier testUpgrade)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2268756) is corrupt (Mismatched instance parameter. Expecting an instance of WeaponData, actually {'this' (function parameter, type Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponBase)}) and cannot be created as IL.");
		}

		public float GetValue(EStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226902A) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void WeaponPassiveChanged(EStat stat)
		{
			UpdateStat(stat);
		}

		private float GetBaseValue(EStat stat)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2268538) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void ApplyStatModifier(StatModifier modifier, int amount, ref float flatValues, ref float additionValues, ref float multiplicationValues)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226855C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool IsCooldown()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2268171) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private float GetCooldown()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226907E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
