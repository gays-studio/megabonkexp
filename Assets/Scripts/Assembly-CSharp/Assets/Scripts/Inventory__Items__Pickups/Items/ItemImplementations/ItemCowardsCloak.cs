using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemCowardsCloak : ItemBase
	{
		private float speedPerAmount;

		private float speedPerStack;

		private int maxStacks;

		private int stacksPerAmount;

		private float extraDurationPerAmount;

		private float stacksResetAtTime;

		private int stacks;

		protected override void OnInitOrAmountChanged()
		{
			RefreshStats();
		}

		private void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x228848B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void AddTemporaryStack()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2288549) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x22885F7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void RefreshStats()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x228839E) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22886D3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2288803) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public ItemCowardsCloak(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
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
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2288988) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
