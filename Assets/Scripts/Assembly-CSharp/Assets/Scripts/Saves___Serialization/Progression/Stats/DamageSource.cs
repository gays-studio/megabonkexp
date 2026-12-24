using System;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Managers;
using UnityEngine;

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{
	public class DamageSource
	{
		public string damageSource;

		public float addedAtTime;

		public float damage;

		public DamageSource(string damageSource, float addedAtTime)
		{
			this.damageSource = damageSource;
			this.addedAtTime = addedAtTime;
		}

		public void AddDamage(float d)
		{
			damage += d;
		}

		public int GetLevel()
		{
			if (Enum.TryParse(typeof(EWeapon), damageSource, ignoreCase: true, out var result))
			{
				return MyPlayer.Instance.inventory.weaponInventory.GetWeaponLevel((EWeapon)result);
			}
			if (Enum.TryParse(typeof(EItem), damageSource, ignoreCase: true, out var result2))
			{
				return MyPlayer.Instance.inventory.itemInventory.GetAmount((EItem)result2);
			}
			return 1;
		}

		public Texture GetIcon()
		{
			if (Enum.TryParse(typeof(EWeapon), damageSource, ignoreCase: true, out var result))
			{
				return DataManager.Instance.GetWeapon((EWeapon)result).GetIcon();
			}
			if (Enum.TryParse(typeof(EItem), damageSource, ignoreCase: true, out var result2))
			{
				return DataManager.Instance.GetItem((EItem)result2).GetIcon();
			}
			if (Enum.TryParse(typeof(EDebuff), damageSource, ignoreCase: true, out var result3))
			{
				return IconManager.Instance.GetDebuffIcon((EDebuff)result3);
			}
			if (damageSource == "Thorns")
			{
				return IconManager.Instance.thornsIcon;
			}
			if (damageSource == "Zap")
			{
				return IconManager.Instance.zapIcon;
			}
			if (damageSource == "Shadowstep")
			{
				return IconManager.Instance.shadowStepIcon;
			}
			if (damageSource == PassiveAbilityBullseye.damageSource)
			{
				return IconManager.Instance.bullseyeIcon;
			}
			return IconManager.Instance.questionMark;
		}
	}
}
