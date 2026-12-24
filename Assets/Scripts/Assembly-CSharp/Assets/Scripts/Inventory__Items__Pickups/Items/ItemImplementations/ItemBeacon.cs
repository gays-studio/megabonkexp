using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemBeacon : ItemBase
	{
		private int extraShrinesPerAmount;

		private float healingRadiusPerAmount;

		private float healingFractionPerInterval;

		public float GetHealingPerInterval()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x228321F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public float GetRadius()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2283265) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public int GetExtraShrines()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2283287) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public ItemBeacon(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x227F810) is corrupt (Instance or field is null) and cannot be created as IL.");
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
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22833A4) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
