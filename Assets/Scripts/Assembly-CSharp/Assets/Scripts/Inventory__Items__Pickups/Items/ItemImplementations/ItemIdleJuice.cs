using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemIdleJuice : ItemBase
	{
		private float damagePerAmount;

		private float maxDamage;

		private float damagePerSecond;

		private Vector3 campfirePos;

		private float setupTime;

		private float distThreshold;

		private float startCampfireTime;

		private bool isCampActive;

		private float currentDamage;

		private float nextUpdateDamageTime;

		private float updateDamageInterval;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2296245) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22962D4) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Component, actually {'this' (function parameter, type Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations.ItemIdleJuice)}) and cannot be created as IL.");
		}

		private void CreateCamp()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22966DF) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void RemoveCamp()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2296653) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public ItemIdleJuice(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2296780) is corrupt (Instance or field is null) and cannot be created as IL.");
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

		public override string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2296880) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
