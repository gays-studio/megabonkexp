using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemFlappyFeathers : ItemBase
	{
		private float speedBoostPerAmount;

		private float jumpHeightAdditionPerAmount;

		private float speedBoost;

		private int extraJumpsPerAmount;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x228DC9E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnJumped(PlayerMovement pm)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x228DD5A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x228DF42) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x228E052) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public ItemFlappyFeathers(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x228E10E) is corrupt (Instance or field is null) and cannot be created as IL.");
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
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x228E1DA) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
