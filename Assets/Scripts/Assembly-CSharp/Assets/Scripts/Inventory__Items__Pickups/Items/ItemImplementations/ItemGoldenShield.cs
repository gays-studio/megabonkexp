using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemGoldenShield : ItemBase
	{
		private float chancePerAmount;

		private float chance;

		private int extraGoldFromOverload;

		private int goldPerAmount;

		private int goldOnHit;

		private float cooldown;

		private float readyAtTime;

		private float nextSelfDamageReadyTime;

		private float selfDamageCooldown;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2292BD8) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		private void OnPlayerTakeDamage(PlayerHealth playerHealth, DamageContainer dc, bool b)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2292C8F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int GetGold()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2293673) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22936F3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2293823) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public ItemGoldenShield(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22938E0) is corrupt (Instance or field is null) and cannot be created as IL.");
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
	}
}
