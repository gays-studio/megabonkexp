using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemBossBuster : ItemBase
	{
		private float damagePerAmount = 0.15f;

		private float additiveDamage;

		protected override void OnInitOrAmountChanged()
		{
			additiveDamage = (float)amount * damagePerAmount;
		}

		public ItemBossBuster(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
		}

		public override void Init()
		{
		}

		public override void Cleanup()
		{
		}

		public override void Tick()
		{
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
			if (dc.enemy != null && (dc.enemy.IsBoss() || dc.enemy.IsElite()))
			{
				itemAttackModifier.AddAdditive(additiveDamage);
			}
		}

		public override bool HasPreAttackProc()
		{
			return true;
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
					"value1",
					$"+{damagePerAmount * 100f}%"
				}
			};
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}
