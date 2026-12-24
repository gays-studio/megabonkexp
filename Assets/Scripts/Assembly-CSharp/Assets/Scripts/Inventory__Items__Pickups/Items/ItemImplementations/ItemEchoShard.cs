using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using UnityEngine.Localization;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemEchoShard : ItemBase
	{
		private static float chancePerAmount = 0.12f;

		public float chance;

		protected override void OnInitOrAmountChanged()
		{
			chance = (float)amount * chancePerAmount;
		}

		public int GetExtraShards()
		{
			if (MyRandom.random.NextDouble() < (double)chance)
			{
				return 1;
			}
			return 0;
		}

		public ItemEchoShard(ItemInventory itemInventoryRef)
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
					"value1",
					$"+{chancePerAmount * 100f}%"
				}
			};
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}
