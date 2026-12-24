using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives
{
	public abstract class WeaponPassive
	{
		public Dictionary<EStat, StatModifiersContainer> statModifiers = new Dictionary<EStat, StatModifiersContainer>();

		protected WeaponBase weaponBase;

		public WeaponPassive(WeaponBase weaponBase)
		{
			this.weaponBase = weaponBase;
		}

		protected void SetStat(StatModifier statModifier)
		{
			if (!statModifiers.ContainsKey(statModifier.stat))
			{
				statModifiers.Add(statModifier.stat, new StatModifiersContainer());
			}
			statModifiers[statModifier.stat].SetModifier(statModifier);
			weaponBase.WeaponPassiveChanged(statModifier.stat);
		}

		public abstract void Init();

		public abstract void Cleanup();
	}
}
