using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemRollerblades : ItemBase
	{
		private float cap;

		private float maxAttackSpeedPerAmount;

		private float updateStatsInterval;

		private float nextUpdateTime;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x229BFB5) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public ItemRollerblades(ItemInventory itemInventoryRef)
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
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x229C0C7) is corrupt (One of the arguments is null) and cannot be created as IL.");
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

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229C25A) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
