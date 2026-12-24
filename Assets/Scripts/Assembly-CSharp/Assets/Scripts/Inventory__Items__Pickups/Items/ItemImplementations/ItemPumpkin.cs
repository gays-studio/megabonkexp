using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemPumpkin : ItemBase
	{
		private int extraPotsPerAmount;

		private float rewardMultiplierPerAmount;

		public float GetRewardMultiplier()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x229B2D5) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public int GetExtraPotsSmall()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x229B2F7) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public int GetExtraPotsBig()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x229B337) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
		}

		public ItemPumpkin(ItemInventory itemInventoryRef)
		{
			//IL_0009: Expected O, but got I4
			base._002Ector((ItemInventory)0);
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
			return 0 != 0;
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override bool HasOnHitEffectProc()
		{
			return 0 != 0;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229B54D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
