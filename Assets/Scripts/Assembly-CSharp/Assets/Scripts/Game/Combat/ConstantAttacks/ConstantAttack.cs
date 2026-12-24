using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Game.Combat.ConstantAttacks
{
	public abstract class ConstantAttack : MonoBehaviour
	{
		public WeaponBase weaponBase;

		public void Set(WeaponBase weaponBase)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22E4D84) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		protected void Awake()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22E4E1E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		protected void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22E500E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		protected abstract void Init();

		protected abstract void OnWeaponStatUpdate(EStat stat, EWeapon weapon);

		protected abstract void OnStatUpdate(EStat stat);

		public abstract float GetAuraRotationSpeed();

		public virtual bool IsManualRotation()
		{
			return 0 != 0;
		}
	}
}
