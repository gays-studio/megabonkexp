using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemPhantomShroud : ItemBase
	{
		private float evasionPerAmount;

		private float damageMultiplierBase;

		private float damageMultiplierPerAmount;

		private float speedAdditionBase;

		private float speedAdditionPerAmount;

		private float timeout;

		private float attackSpeedPerStack;

		private float damagePerStack;

		private int stacks;

		private int maxStacks;

		private bool hasEvaded;

		private float speedResetAtTime;

		private bool hasSpeed;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x229A7BE) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		private void OnEvade(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x229A880) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x229A9F5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x229AB15) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override bool HasPreAttackProc()
		{
			return true;
		}

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229ABD3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229AD03) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public ItemPhantomShroud(ItemInventory itemInventoryRef)
		{
			//IL_0009: Expected O, but got I4
			base._002Ector((ItemInventory)0);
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
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229AE94) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
