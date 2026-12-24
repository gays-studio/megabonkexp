using System;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
	public class WeaponBase
	{
		private float usedWeaponAtTime;

		public WeaponData weaponData;

		public int level;

		private Dictionary<EStat, float> weaponStats = new Dictionary<EStat, float>();

		private List<List<StatModifier>> upgrades;

		private WeaponPassive passive;

		public static Action<EStat, EWeapon> A_WeaponStatUpdate;

		public bool enabled { get; private set; } = true;

		public WeaponBase(WeaponData data)
		{
			level = 1;
			weaponData = data;
			upgrades = new List<List<StatModifier>>();
			passive = WeaponPassiveFactory.GetWeaponPassive(this);
			if (passive != null)
			{
				passive.Init();
			}
			foreach (EStat key in weaponData.baseStats.Keys)
			{
				UpdateStat(key);
			}
		}

		public void Cleanup()
		{
			if (passive != null)
			{
				passive.Cleanup();
			}
		}

		public void Disable()
		{
			enabled = false;
		}

		public void Enable()
		{
			enabled = true;
		}

		public void Use()
		{
			if (enabled && !IsCooldown())
			{
				WeaponUtility.WeaponAttack(this);
				usedWeaponAtTime = MyTime.time;
			}
		}

		public void Upgrade(List<StatModifier> upgradeOffer)
		{
			if (upgradeOffer == null)
			{
				level++;
				return;
			}
			if (upgradeOffer.Count > 0)
			{
				upgrades.Add(upgradeOffer);
			}
			level++;
			foreach (StatModifier item in upgradeOffer)
			{
				UpdateStat(item.stat);
			}
		}

		private void UpdateStat(EStat stat)
		{
			float baseValue = GetBaseValue(stat);
			float flatValues = 0f;
			float additionValues = 0f;
			float multiplicationValues = 1f;
			foreach (List<StatModifier> upgrade in upgrades)
			{
				foreach (StatModifier item in upgrade)
				{
					if (item.stat == stat)
					{
						ApplyStatModifier(item, 1, ref flatValues, ref additionValues, ref multiplicationValues);
					}
				}
			}
			if (passive != null)
			{
				foreach (KeyValuePair<EStat, StatModifiersContainer> statModifier in passive.statModifiers)
				{
					if (statModifier.Key != stat)
					{
						continue;
					}
					foreach (StatModifier modifier in statModifier.Value.GetModifiers())
					{
						ApplyStatModifier(modifier, 1, ref flatValues, ref additionValues, ref multiplicationValues);
					}
				}
			}
			float value = (baseValue + flatValues) * (1f + additionValues) * multiplicationValues;
			weaponStats[stat] = value;
			A_WeaponStatUpdate?.Invoke(stat, weaponData.eWeapon);
		}

		public float GetTestUpdateStat(EStat stat, StatModifier testUpgrade)
		{
			float baseValue = GetBaseValue(stat);
			float flatValues = 0f;
			float additionValues = 0f;
			float multiplicationValues = 1f;
			foreach (List<StatModifier> upgrade in upgrades)
			{
				foreach (StatModifier item in upgrade)
				{
					if (item.stat == stat)
					{
						ApplyStatModifier(item, 1, ref flatValues, ref additionValues, ref multiplicationValues);
					}
				}
			}
			if (passive != null)
			{
				foreach (KeyValuePair<EStat, StatModifiersContainer> statModifier in passive.statModifiers)
				{
					if (statModifier.Key != stat)
					{
						continue;
					}
					foreach (StatModifier modifier in statModifier.Value.GetModifiers())
					{
						ApplyStatModifier(modifier, 1, ref flatValues, ref additionValues, ref multiplicationValues);
					}
				}
			}
			ApplyStatModifier(testUpgrade, 1, ref flatValues, ref additionValues, ref multiplicationValues);
			return (baseValue + flatValues) * (1f + additionValues) * multiplicationValues;
		}

		public float GetValue(EStat stat)
		{
			float num = weaponStats[stat];
			if (stat == EStat.AttackSpeed)
			{
				return Math.Max(0.01f, num);
			}
			return num;
		}

		public void WeaponPassiveChanged(EStat stat)
		{
			UpdateStat(stat);
		}

		private float GetBaseValue(EStat stat)
		{
			return weaponData.GetBaseStat(stat);
		}

		private void ApplyStatModifier(StatModifier modifier, int amount, ref float flatValues, ref float additionValues, ref float multiplicationValues)
		{
			switch (modifier.modifyType)
			{
			case EStatModifyType.Addition:
				additionValues += modifier.GetModificationTotal(amount);
				break;
			case EStatModifyType.Multiplication:
				multiplicationValues *= modifier.GetModificationTotal(amount);
				break;
			case EStatModifyType.Flat:
				flatValues += modifier.GetModificationTotal(amount);
				break;
			}
		}

		private bool IsCooldown()
		{
			return MyTime.time <= usedWeaponAtTime + GetCooldown();
		}

		private float GetCooldown()
		{
			return WeaponUtility.GetWeaponCooldown(this);
		}
	}
}
