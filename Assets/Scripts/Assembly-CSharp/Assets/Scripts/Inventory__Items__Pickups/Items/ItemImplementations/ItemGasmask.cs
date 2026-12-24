using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemGasmask : ItemBase
	{
		private float armorPerStack;

		private float overhealPerStack;

		private float maxArmorPerAmount;

		private float maxOverhealPerAmount;

		private float maxArmor;

		private float maxOverheal;

		private int lastStoredStacks;

		private float updateInverval;

		private float nextUpdateTime;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x228E94A) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		private void UpdateRetaliation()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x228E98D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int GetNumPoisonedEnemies()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x228EADB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnStageStarted()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x228EB4B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Tick()
		{
		}

		public ItemGasmask(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x228EC4B) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x228ECC1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x228EDA1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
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

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x228EEC7) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
