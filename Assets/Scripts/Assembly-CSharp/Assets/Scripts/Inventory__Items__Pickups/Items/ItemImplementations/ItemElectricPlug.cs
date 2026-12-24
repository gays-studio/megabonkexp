using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemElectricPlug : ItemBase
	{
		public static string damageSource;

		private DamageContainer reuseDc = new DamageContainer(0.5f, EItem.ElectricPlug.ToString());

		private float radius = 13f;

		private float radiusPerAmount = 4f;

		private int targets = 15;

		private int targetsPerAmount = 4;

		private int targetsDefault = 6;

		protected override void OnInitOrAmountChanged()
		{
			radius = 12f + radiusPerAmount * PlayerStats.GetStat(EStat.SizeMultiplier);
			targets = targetsDefault + targetsPerAmount * (amount - 1);
		}

		private float GetDamage()
		{
			return MyPlayer.Instance.GetBaseDamage() * 0.8f;
		}

		public override void Init()
		{
			PlayerHealth.A_DamagePlayerCalled += OnPlayerHit;
		}

		public override void Cleanup()
		{
			PlayerHealth.A_DamagePlayerCalled -= OnPlayerHit;
		}

		private void OnPlayerHit()
		{
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, MyPlayer.Instance.transform.position, radius, out var buffer);
			int num = 0;
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy))
				{
					Vector3 normalized = (enemy.transform.position - MyPlayer.Instance.transform.position).normalized;
					reuseDc = WeaponUtility.GetDamageContainer(reuseDc, GetDamage(), 0.5f, damageSource, normalized, enemy);
					reuseDc.element = EElement.Lightning;
					reuseDc.knockback = PlayerStats.GetStat(EStat.KnockbackMultiplier) * 1.5f;
					enemy.DamageFromPlayerOther(reuseDc);
					EffectManager.Instance.EnemyHitEffect(enemy.GetCenterPosition(), Vector3.zero, hitEnemy: true, damageSource, null, useSfx: true);
					num++;
					if (num >= targets)
					{
						break;
					}
				}
			}
			EffectManager.Instance.ElectricalPlugEffect();
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override bool HasOnHitEffectProc()
		{
			return false;
		}

		public ItemElectricPlug(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
		}

		public override void Tick()
		{
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
		}

		public override bool HasPreAttackProc()
		{
			return false;
		}

		static ItemElectricPlug()
		{
			damageSource = EItem.ElectricPlug.ToString();
		}
	}
}
