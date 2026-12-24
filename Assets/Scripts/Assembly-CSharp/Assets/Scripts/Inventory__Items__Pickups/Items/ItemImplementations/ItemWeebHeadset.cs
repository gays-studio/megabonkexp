using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemWeebHeadset : ItemBase
	{
		public float charmChancePerAmount;

		private float durationPerAmount;

		private float charmDuration;

		private float charmChance;

		private int maxProcsPerTick;

		private int numProcsThisTick;

		public ItemWeebHeadset(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A179E) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x22A17CF) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A1807) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A18A0) is corrupt (Instance or field is null) and cannot be created as IL.");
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
	}
}
