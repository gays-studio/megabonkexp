using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemFlappyFeathers : ItemBase
	{
		private float speedBoostPerAmount = 2.2f;

		private float jumpHeightAdditionPerAmount = 0.15f;

		private float speedBoost;

		private int extraJumpsPerAmount = 1;

		protected override void OnInitOrAmountChanged()
		{
			SetStat(new StatModifier
			{
				stat = EStat.JumpHeight,
				modifyType = EStatModifyType.Addition,
				modification = (float)amount * jumpHeightAdditionPerAmount
			});
			SetStat(new StatModifier
			{
				stat = EStat.ExtraJumps,
				modifyType = EStatModifyType.Flat,
				modification = extraJumpsPerAmount * amount
			});
			speedBoost = (float)amount * speedBoostPerAmount;
		}

		private void OnJumped(PlayerMovement pm)
		{
			Vector3 normalized = VectorExtensions.XZVector(pm.GetWishDir()).normalized;
			pm.GetRb().velocity += normalized * speedBoost;
		}

		public override void Init()
		{
			PlayerMovement.A_Jumped += OnJumped;
		}

		public override void Cleanup()
		{
			PlayerMovement.A_Jumped -= OnJumped;
		}

		public ItemFlappyFeathers(ItemInventory itemInventoryRef)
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

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.ExtraJumps) ?? "");
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}
