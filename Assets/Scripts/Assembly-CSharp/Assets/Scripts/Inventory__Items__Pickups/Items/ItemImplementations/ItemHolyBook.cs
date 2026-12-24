using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemHolyBook : ItemBase
	{
		public static Action<float> A_OnUse;

		private float maxHpPerAmount;

		private float hpRegenPerAmount;

		private float overhealPerAmount;

		private float radius;

		private float radiusPerAmount;

		private float healsThisTick;

		private float nextDamageTime;

		private float cooldown;

		private string damageSource;

		private DamageContainer dc;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2294F3E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public ItemHolyBook(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2295098) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22951E3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2295313) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnHeal(PlayerHealth ph, float hpHealed, bool isShield)
		{
			if (ph != null)
			{
			}
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x229550A) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.StackPointer) and cannot be created as IL.");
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
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2295976) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
