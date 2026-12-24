using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives
{
	public abstract class WeaponPassive
	{
		public Dictionary<EStat, StatModifiersContainer> statModifiers;

		protected WeaponBase weaponBase;

		public WeaponPassive(WeaponBase weaponBase)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x226B08D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		protected void SetStat(StatModifier statModifier)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226B131) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public abstract void Init();

		public abstract void Cleanup();
	}
}
