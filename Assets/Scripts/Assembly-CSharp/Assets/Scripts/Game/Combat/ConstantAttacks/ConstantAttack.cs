using System;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using UnityEngine;

namespace Assets.Scripts.Game.Combat.ConstantAttacks
{
	public abstract class ConstantAttack : MonoBehaviour
	{
		public WeaponBase weaponBase;

		public void Set(WeaponBase weaponBase)
		{
			this.weaponBase = weaponBase;
			Init();
		}

		protected void Awake()
		{
			PlayerStatsNew.A_StatUpdate = (Action<EStat>)Delegate.Combine(PlayerStatsNew.A_StatUpdate, new Action<EStat>(OnStatUpdate));
			WeaponBase.A_WeaponStatUpdate = (Action<EStat, EWeapon>)Delegate.Combine(WeaponBase.A_WeaponStatUpdate, new Action<EStat, EWeapon>(OnWeaponStatUpdate));
		}

		protected void OnDestroy()
		{
			PlayerStatsNew.A_StatUpdate = (Action<EStat>)Delegate.Remove(PlayerStatsNew.A_StatUpdate, new Action<EStat>(OnStatUpdate));
			WeaponBase.A_WeaponStatUpdate = (Action<EStat, EWeapon>)Delegate.Remove(WeaponBase.A_WeaponStatUpdate, new Action<EStat, EWeapon>(OnWeaponStatUpdate));
		}

		protected abstract void Init();

		protected abstract void OnWeaponStatUpdate(EStat stat, EWeapon weapon);

		protected abstract void OnStatUpdate(EStat stat);

		public abstract float GetAuraRotationSpeed();

		public virtual bool IsManualRotation()
		{
			return false;
		}
	}
}
