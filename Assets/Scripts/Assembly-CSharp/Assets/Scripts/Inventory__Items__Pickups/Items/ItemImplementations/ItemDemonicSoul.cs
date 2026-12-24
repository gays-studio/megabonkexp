using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemDemonicSoul : ItemBase
	{
		private static readonly float attackDamagePerStack;

		private int maxStacksPerAmount;

		private int stacks;

		private int maxStacks;

		private int lastUsedStacks;

		private float nextUpdateTime;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x228B7CF) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x228B7E8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x228B8A3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x228B9A3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x228BAD3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public ItemDemonicSoul(ItemInventory itemInventoryRef)
		{
			//IL_0009: Expected O, but got I4
			base._002Ector((ItemInventory)0);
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
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x228BDCE) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
