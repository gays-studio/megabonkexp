using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemGoldenShield : ItemBase
	{
		private float chancePerAmount = 1f;

		private float chance;

		private int extraGoldFromOverload;

		private int goldPerAmount = 6;

		private int goldOnHit;

		private float cooldown = 0.1f;

		private float readyAtTime;

		private float nextSelfDamageReadyTime;

		private float selfDamageCooldown = 0.2f;

		protected override void OnInitOrAmountChanged()
		{
			chance = (float)amount * chancePerAmount;
			int num = Mathf.Min((int)((float)MyPlayer.Instance.inventory.GetCharacterLevel() * 0.2f), 20);
			goldOnHit = amount * (goldPerAmount + num);
		}

		private void OnPlayerTakeDamage(PlayerHealth playerHealth, DamageContainer dc, bool b)
		{
			if (MyTime.time < readyAtTime)
			{
				return;
			}
			float num = 1f;
			if (PlayerHealth.selfDamageSources.Contains(dc.damageSource))
			{
				if (MyTime.time < nextSelfDamageReadyTime)
				{
					return;
				}
				nextSelfDamageReadyTime = MyTime.time + selfDamageCooldown;
				num = 0.1f;
			}
			readyAtTime = MyTime.time + cooldown;
			int num2 = Mathf.Max(1, Mathf.RoundToInt((float)GetGold() * num));
			MoneyUtility.SpawnMoney(num2, MyPlayer.Instance.transform.position);
		}

		private int GetGold()
		{
			return goldOnHit;
		}

		public override void Init()
		{
			PlayerHealth.A_TakeDamage += OnPlayerTakeDamage;
		}

		public override void Cleanup()
		{
			PlayerHealth.A_TakeDamage -= OnPlayerTakeDamage;
		}

		public ItemGoldenShield(ItemInventory itemInventoryRef)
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

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override bool HasOnHitEffectProc()
		{
			return false;
		}
	}
}
