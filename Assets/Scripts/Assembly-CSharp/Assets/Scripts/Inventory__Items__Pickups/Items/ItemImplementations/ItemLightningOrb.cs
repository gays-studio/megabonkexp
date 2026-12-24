using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemLightningOrb : ItemBase
	{
		public float procChancePerAmount;

		private float procChance;

		private float stunChancePerAmount;

		private float stunChance;

		private float baseRadius;

		public float damageRatio;

		public float damageRatioPerAmount;

		private float foundEnemiesAtTime;

		private string damageSource;

		private DamageContainer yepDc;

		private List<int> availableIndexes;

		private int numEnemies;

		private Collider[] enemies;

		public ItemLightningOrb(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2298244) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2298379) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2298407) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22984D7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		private void TryProcStun(DamageContainer dc, float overrideProcCoefficient = -1f)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22988D2) is corrupt (One of the arguments is null) and cannot be created as IL.");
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

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22989CD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
