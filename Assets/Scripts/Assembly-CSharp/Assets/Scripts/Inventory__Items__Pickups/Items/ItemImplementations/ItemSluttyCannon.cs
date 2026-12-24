using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemSluttyCannon : ItemBase
	{
		private float procChance;

		public float procChancePerAmount;

		public float damageRatio;

		public float damageRatioPerAmount;

		private string damageSource;

		private Dictionary<GameObject, Rocket> rocketLookup;

		private int maxProcsPerTick;

		private int numProcsThisTick;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x229D179) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x229D257) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x229D470) is corrupt (Instance or field is null) and cannot be created as IL.");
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

		public ItemSluttyCannon(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x229D511) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229D60D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
