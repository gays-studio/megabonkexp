using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemCampfire : ItemBase
	{
		private float healthRegenPerMinutePerAmount;

		private float healthRegen;

		public Campfire campfire;

		private Vector3 campfirePos;

		private float setupTime;

		private float distThreshold;

		private float startCampfireTime;

		private bool isCampActive;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2287675) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public ItemCampfire(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x227F3C0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public override void Init()
		{
		}

		public override void Cleanup()
		{
			RemoveCamp();
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22877B6) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Component, actually {'this' (function parameter, type Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations.ItemCampfire)}) and cannot be created as IL.");
		}

		private void CreateCamp()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2287A49) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void RemoveCamp()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22876C8) is corrupt (One of the arguments is null) and cannot be created as IL.");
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
