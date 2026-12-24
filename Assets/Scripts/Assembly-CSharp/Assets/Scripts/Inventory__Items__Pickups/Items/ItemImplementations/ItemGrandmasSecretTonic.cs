using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemGrandmasSecretTonic : ItemBase
	{
		private float critChanceTotal;

		private float baseRadius;

		private float radiusPerAmount;

		private float maxRadius;

		private float radius;

		private float damageSpreadMultiplier;

		private float procChance;

		private DamageContainer procDc;

		private string damageSource;

		private Dictionary<Collider, float> numTimesEnemiesHit;

		private float totalDamage;

		private readonly List<Collider> _tmpKeys;

		private int maxProcsPerTick;

		private int numProcsThisTick;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2293D9D) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public ItemGrandmasSecretTonic(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2293E96) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2293FFD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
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
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x22940E1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		public override void LateFixedUpdate()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2294399) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2294AF0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2294B72) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
