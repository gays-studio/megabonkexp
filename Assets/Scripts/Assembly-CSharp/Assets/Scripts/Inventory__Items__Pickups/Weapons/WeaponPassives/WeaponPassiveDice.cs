using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives
{
	public class WeaponPassiveDice : WeaponPassive
	{
		private int stacks;

		private float critPer6 = 0.005f;

		private string movingStatName = "DiceCritChance";

		private static float maxRollsUpgradesPerMinute = 100f;

		private float rollCooldown = maxRollsUpgradesPerMinute / 60f;

		private float nextRollTime;

		private float accumulatedCritChance;

		public override void Init()
		{
			ProjectileDice.A_RollSix += OnStackAdded;
		}

		public override void Cleanup()
		{
			ProjectileDice.A_RollSix -= OnStackAdded;
		}

		private void OnStackAdded()
		{
			if (!(MyTime.time < nextRollTime))
			{
				nextRollTime = MyTime.time + rollCooldown;
				stacks++;
				accumulatedCritChance = (float)stacks * critPer6;
				StatModifier stat = new StatModifier
				{
					modification = accumulatedCritChance,
					stat = EStat.CritChance,
					modifyType = EStatModifyType.Flat
				};
				SetStat(stat);
			}
		}

		public WeaponPassiveDice(WeaponBase weaponBase)
			: base(weaponBase)
		{
		}
	}
}
