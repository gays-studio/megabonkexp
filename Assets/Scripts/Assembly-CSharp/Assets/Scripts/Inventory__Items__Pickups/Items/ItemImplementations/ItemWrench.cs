using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemWrench : ItemBase
	{
		private float chargeSpeedIncrease;

		private float chargeRewardIncrease;

		public float GetChargeSpeedIncrease()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x22A1BD5) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public float GetChargeRewardMultiplier()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x22A1BE5) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		protected override void OnInitOrAmountChanged()
		{
		}

		public ItemWrench(ItemInventory itemInventoryRef)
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

		public override string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22A1D55) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
