using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Utility;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.WeaponPassives
{
	public class WeaponPassiveBloodMagic : WeaponPassive
	{
		private int stacks;

		private float stackChance = 0.05f;

		private static string bloodMagicDamageSource;

		private static float maxRollsUpgradesPerMinute;

		private float rollCooldown = maxRollsUpgradesPerMinute / 60f;

		private float nextReadyTime;

		public override void Init()
		{
			Enemy.A_EnemyDied += OnEnemyDied;
		}

		public override void Cleanup()
		{
			Enemy.A_EnemyDied -= OnEnemyDied;
		}

		private void OnEnemyDied(Enemy enemy, DamageContainer dc)
		{
			if (dc == null || MyTime.time < nextReadyTime || dc.damageSource != bloodMagicDamageSource || MyRandom.random.NextDouble() >= (double)stackChance)
			{
				return;
			}
			nextReadyTime = MyTime.time + rollCooldown;
			stacks++;
			StatInventory statInventory = MyPlayer.Instance.inventory.statInventory;
			StatModifier statModifier = new StatModifier
			{
				modification = stacks,
				stat = EStat.MaxHealth,
				modifyType = EStatModifyType.Flat
			};
			statInventory.ChangeMovingStat(bloodMagicDamageSource, statModifier);
			MyStats.AddValue(EMyStat.bloodMagicProcs, 1f);
		}

		public WeaponPassiveBloodMagic(WeaponBase weaponBase)
			: base(weaponBase)
		{
		}

		static WeaponPassiveBloodMagic()
		{
			bloodMagicDamageSource = EWeapon.BloodMagic.ToString();
			maxRollsUpgradesPerMinute = 100f;
		}
	}
}
