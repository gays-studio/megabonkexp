using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemScarf : ItemBase
	{
		private float damageAddPerAmount;

		private float damageAdd;

		private float lastValueSet;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x229C35A) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
		}

		public override bool HasPreAttackProc()
		{
			return 0 != 0;
		}

		private void OnGroundedChange(bool grounded)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x229C587) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void UpdateDamage(bool grounded)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x229C4B7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public ItemScarf(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x229C620) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229C691) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229C7B1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Tick()
		{
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override bool HasOnHitEffectProc()
		{
			return 0 != 0;
		}

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229C91A) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
