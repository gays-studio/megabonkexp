using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemBeefyRing : ItemBase
	{
		private int maxHpPerStack;

		private float powerPerHpPerAmount;

		private int lastStoredMaxHp;

		private float nextUpdateTime;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2283509) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void RefreshPower()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22835B5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Tick()
		{
		}

		public override void Init()
		{
		}

		public override void Cleanup()
		{
		}

		public ItemBeefyRing(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
		}

		public override bool HasPreAttackProc()
		{
			return 0 != 0;
		}

		public override bool HasOnHitEffectProc()
		{
			return 0 != 0;
		}

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x228384D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
