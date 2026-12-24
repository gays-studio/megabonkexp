using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemToxicBarrel : ItemBase
	{
		public static Action<float> A_OnUse;

		private float radius;

		private float radiusPerAmount;

		private int poisonStacksPerAmount;

		private int poisonStacks;

		private float cooldown;

		private float readyAtTime;

		private float poisonDuration;

		private string damageSource;

		private DamageContainer dc;

		protected override void OnInitOrAmountChanged()
		{
			radius = (float)amount * radiusPerAmount + 7f;
			poisonStacks = poisonStacksPerAmount * amount;
		}

		public override void Init()
		{
			PlayerHealth.A_TakeDamage += OnTakeDamage;
		}

		public override void Cleanup()
		{
			PlayerHealth.A_TakeDamage -= OnTakeDamage;
		}

		private void OnTakeDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
		{
			if (!(MyTime.time < readyAtTime))
			{
				readyAtTime = MyTime.time + cooldown;
				Activate();
			}
		}

		private void Activate()
		{
			float num = radius * PlayerStats.GetStat(EStat.SizeMultiplier);
			Collider[] buffer;
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, MyPlayer.Instance.transform.position, num, out buffer);
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy))
				{
					enemy.AddDebuff(EDebuff.Poison, null, poisonDuration, poisonStacks);
				}
			}
			A_OnUse?.Invoke(num);
		}

		public override void Tick()
		{
		}

		public ItemToxicBarrel(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			radiusPerAmount = 1f;
			poisonStacksPerAmount = 5;
			cooldown = 0.25f;
			poisonDuration = 5f;
			damageSource = EItem.ToxicBarrel.ToString();
			dc = new DamageContainer(0.5f, EItem.ToxicBarrel.ToString());
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
		}

		public override bool HasPreAttackProc()
		{
			return false;
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override bool HasOnHitEffectProc()
		{
			return false;
		}
	}
}
