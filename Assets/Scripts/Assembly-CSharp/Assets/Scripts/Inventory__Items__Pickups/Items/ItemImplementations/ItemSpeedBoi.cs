using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemSpeedBoi : ItemBase
	{
		private float damageMultiplierDuringFreeze;

		private float duration;

		private float durationPerAmount;

		private float normalCooldown;

		private float slowdownReadyAtTime;

		public static Action A_Slowdown;

		private float slowdownHpRatio;

		public ItemSpeedBoi(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x229EDF0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229EECF) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229F16F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void RefreshTimeScale()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x229F388) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x229F575) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		private void OnTakeDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x229F5B7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void Slowdown()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x229F6AE) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private void ResetStats()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229F51D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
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

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229F821) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
