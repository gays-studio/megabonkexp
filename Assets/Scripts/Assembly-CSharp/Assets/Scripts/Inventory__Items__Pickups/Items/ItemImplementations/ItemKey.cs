using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemKey : ItemBase
	{
		private float chancePerStack;

		private float currentChance;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2297BE9) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public float GetChance()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2297C15) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public ItemKey(ItemInventory itemInventoryRef)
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
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2297D20) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
