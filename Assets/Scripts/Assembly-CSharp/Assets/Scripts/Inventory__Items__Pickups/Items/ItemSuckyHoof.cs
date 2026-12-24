using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{
	public class ItemSuckyHoof : ItemBase
	{
		private float range;

		private float interval;

		private float nextSuckTime;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x227F871) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x227F996) is corrupt (Mismatched instance parameter. Expecting an instance of EffectManager, actually {'this' (function parameter, type Assets.Scripts.Inventory__Items__Pickups.Items.ItemSuckyHoof)}) and cannot be created as IL.");
		}

		public ItemSuckyHoof(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x227F390) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public override void Init()
		{
		}

		public override void Cleanup()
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
	}
}
