using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemRollerblades : ItemBase
	{
		private float cap;

		private float maxAttackSpeedPerAmount;

		private float updateStatsInterval;

		private float nextUpdateTime;

		protected override void OnInitOrAmountChanged()
		{
			cap = (float)amount * maxAttackSpeedPerAmount;
		}

		public ItemRollerblades(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			maxAttackSpeedPerAmount = 0.4f;
			updateStatsInterval = 0.25f;
		}

		public override void Init()
		{
		}

		public override void Cleanup()
		{
		}

		public override void Tick()
		{
			if (!(MyTime.time < nextUpdateTime))
			{
				nextUpdateTime = MyTime.time + updateStatsInterval;
				float num = MyPlayer.Instance.playerMovement.GetSpeedHorizontal() / MyPlayer.Instance.baseMovementSpeed;
				StatModifier statModifier = new StatModifier
				{
					modification = Mathf.Clamp(num - 1f, 0f, cap) * (float)amount,
					stat = EStat.AttackSpeed,
					modifyType = EStatModifyType.Flat
				};
				SetStat(statModifier);
			}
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

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.AttackSpeed) ?? "");
			dictionary.Add("value1", $"{maxAttackSpeedPerAmount * 100f}%");
			return dictionary;
		}
	}
}
