using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemZaWarudo : ItemBase
	{
		public static float freezeTime;

		protected override void OnInitOrAmountChanged()
		{
		}

		public ItemZaWarudo(ItemInventory itemInventoryRef)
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
	}
}
