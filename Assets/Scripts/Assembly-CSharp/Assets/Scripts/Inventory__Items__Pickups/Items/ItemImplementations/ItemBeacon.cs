using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.UI.Localization;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemBeacon : ItemBase
	{
		private int extraShrinesPerAmount = 2;

		private float healingRadiusPerAmount = 2f;

		private float healingFractionPerInterval = 0.025f;

		public float GetHealingPerInterval()
		{
			return 0f + (float)MyPlayer.Instance.inventory.playerHealth.maxHp * (healingFractionPerInterval * (float)amount);
		}

		public float GetRadius()
		{
			return 8f + (float)amount * healingRadiusPerAmount;
		}

		public int GetExtraShrines()
		{
			return extraShrinesPerAmount * amount;
		}

		public ItemBeacon(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
		}

		public override void Init()
		{
		}

		public override void Cleanup()
		{
		}

		protected override void OnInitOrAmountChanged()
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
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{
					"charge_shrine",
					LocalizationUtility.GetLocalizedString("Game_Interactables", "CHARGE_SHRINE_NAME")
				},
				{
					"value",
					$"+{extraShrinesPerAmount}"
				}
			};
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}
