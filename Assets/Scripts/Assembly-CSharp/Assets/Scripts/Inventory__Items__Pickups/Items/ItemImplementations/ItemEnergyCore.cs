using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemEnergyCore : ItemBase
	{
		private int orbsPerAmount;

		private int numOrbs;

		private float range;

		private float cooldown;

		private float cooldownPerOrb;

		private float nextSpawnTime;

		private int orbsLeftToShoot;

		private float nextOrbTime;

		private string damageSource;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x228D6C7) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		private float GetDamage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x228D70B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x228D827) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private void FireOrb(int index)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x228D8F1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public ItemEnergyCore(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x228DBB5) is corrupt (Instance or field is null) and cannot be created as IL.");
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

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override bool HasOnHitEffectProc()
		{
			return 0 != 0;
		}
	}
}
