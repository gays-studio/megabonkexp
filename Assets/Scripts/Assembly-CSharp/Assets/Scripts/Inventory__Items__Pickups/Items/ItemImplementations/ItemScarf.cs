using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemScarf : ItemBase
	{
		private float damageAddPerAmount;

		private float damageAdd;

		private float lastValueSet;

		protected override void OnInitOrAmountChanged()
		{
			damageAdd = (float)amount * damageAddPerAmount;
			if (!((UnityEngine.Object)MyPlayer.Instance == (UnityEngine.Object)null))
			{
				UpdateDamage(MyPlayer.Instance.playerMovement.grounded);
			}
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
		}

		public override bool HasPreAttackProc()
		{
			return false;
		}

		private void OnGroundedChange(bool grounded)
		{
			UpdateDamage(grounded);
		}

		private void UpdateDamage(bool grounded)
		{
			float num = (grounded ? 0f : damageAdd);
			if (num != lastValueSet)
			{
				lastValueSet = num;
				StatModifier statModifier = new StatModifier
				{
					modification = num,
					stat = EStat.DamageMultiplier,
					modifyType = EStatModifyType.Addition
				};
				SetStat(statModifier);
			}
		}

		public ItemScarf(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			damageAddPerAmount = 0.5f;
		}

		public override void Init()
		{
			PlayerMovement.A_Grounded += OnGroundedChange;
		}

		public override void Cleanup()
		{
			PlayerMovement.A_Grounded -= OnGroundedChange;
		}

		public override void Tick()
		{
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
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.DamageMultiplier) ?? "");
			dictionary.Add("value1", $"{damageAddPerAmount * 100f}%");
			return dictionary;
		}
	}
}
