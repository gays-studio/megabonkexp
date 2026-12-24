using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemJoesDagger : ItemBase
	{
		private float attackDamagePerProcPerAmount;

		private float attackDamagePerProc;

		private float executionChance;

		private float accumulatedDamaged;

		private int stacks;

		private int maxStacks;

		private int lastUsedStacks;

		private float nextUpdateTime;

		private string damageSource;

		private const float maxRollsPerMinute = 200f;

		private float rollCooldown;

		private float nextRollTime;

		private int joesProcs;

		private float nextProcTime;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2296985) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x2296A28) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnEnemyDamage(Enemy e, DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2296AC0) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2296C23) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2296D53) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public ItemJoesDagger(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2296E47) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2296EE9) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override bool HasPreAttackProc()
		{
			return true;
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
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22970D3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
