using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemSnek : ItemBase
	{
		private float poisonChancePerAmount;

		private float poisonBurstChancePerAmount;

		private float poisonChanceTotal;

		private float poisonBurstChanceTotal;

		public float damageRatio;

		public float damageRatioPerAmount;

		private int procsSinceLastTick;

		private HashSet<Enemy> queuedExplosionEnemies;

		private string damageSource;

		private DamageContainer reuseDc;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x229D6C1) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x229D7A6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		public ItemSnek(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229DCC7) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Init()
		{
		}

		public override void Cleanup()
		{
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x229DE8D) is corrupt (One of the arguments is null) and cannot be created as IL.");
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
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229E42D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
