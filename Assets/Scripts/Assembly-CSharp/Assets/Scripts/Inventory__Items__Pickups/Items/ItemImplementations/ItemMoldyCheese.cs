using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemMoldyCheese : ItemBase
	{
		private float chanceToStackPerAmount;

		private float totalChance;

		private int procsSinceLastTick;

		public ItemMoldyCheese(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2299DA0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2299DB5) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2299E09) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		public override void Init()
		{
		}

		public override void Cleanup()
		{
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2299F58) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
		}

		public override bool HasPreAttackProc()
		{
			return 0 != 0;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229A000) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
