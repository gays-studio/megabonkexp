using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using UnityEngine;
using UnityEngine.Localization;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemKevin : ItemBase
	{
		private float damageChancePerAmount = 0.25f;

		private float damageChance;

		private int numHits;

		public static string damageSource;

		public static Action<int> A_PunchedByKevin;

		protected override void OnInitOrAmountChanged()
		{
			damageChance = (float)amount * damageChancePerAmount;
		}

		public override void Init()
		{
			Enemy.A_Damage += OnEnemyDamaged;
		}

		public override void Cleanup()
		{
			Enemy.A_Damage -= OnEnemyDamaged;
		}

		private void OnEnemyDamaged(Enemy enemy, DamageContainer dc)
		{
			if (MyPlayer.Instance.inventory.playerHealth.hp > 1)
			{
				numHits++;
			}
		}

		private void CheckSelfDamage()
		{
			if (MyPlayer.Instance.inventory.playerHealth.hp <= 1)
			{
				return;
			}
			int num = 0;
			int obj = ((numHits > 0) ? 1 : 0);
			for (int i = 0; i < numHits; i++)
			{
				int num2 = Mathf.FloorToInt(damageChance);
				num += num2;
				if (MyRandom.random.NextDouble() < (double)(damageChance - (float)num2))
				{
					num++;
				}
			}
			numHits = 0;
			if (MyPlayer.Instance.inventory.playerHealth.hp - num <= 1)
			{
				num = MyPlayer.Instance.inventory.playerHealth.hp - 1;
			}
			if (num > 0)
			{
				MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(num, 0f, Vector3.up, ignoreShield: true, damageSource, DcFlags.BypassAll, EDamageEffect.None, null);
			}
			A_PunchedByKevin?.Invoke(obj);
		}

		public override void Tick()
		{
			CheckSelfDamage();
		}

		public ItemKevin(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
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

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("value1", $"+{damageChancePerAmount * 100f}%");
			return localizedString.GetLocalizedString(dictionary);
		}

		static ItemKevin()
		{
			damageSource = EItem.Kevin.ToString();
		}
	}
}
