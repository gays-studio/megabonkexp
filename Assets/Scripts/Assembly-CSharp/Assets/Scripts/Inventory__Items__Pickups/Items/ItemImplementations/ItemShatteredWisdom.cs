using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemShatteredWisdom : ItemBase
	{
		private static float damage;

		public static float procCoefficient;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x229CA01) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float GetDamage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x229CADB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public ItemShatteredWisdom(ItemInventory itemInventoryRef)
		{
			//IL_0009: Expected O, but got I4
			base._002Ector((ItemInventory)0);
		}

		public override void Init()
		{
		}

		public override void Cleanup()
		{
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

		static ItemShatteredWisdom()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x229CBDE) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
