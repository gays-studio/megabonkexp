using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemGhost : ItemBase
	{
		public const int maxGhosts = 100;

		private int numGhosts;

		private int numGhostsPerAmount;

		private string damageSource;

		protected override void OnInitOrAmountChanged()
		{
		}

		private void OnInteracted(BaseInteractable interactable, bool success)
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x228EF7E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SpawnGhost()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x228EFD6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private float GetDuration()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x228F178) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private float GetDamage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x228F10B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x228F1F2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x228F302) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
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

		public ItemGhost(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x228F429) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
