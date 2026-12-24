using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemGoldenSneakers : ItemBase
	{
		private float goldPerMeter;

		private float goldPerMeterBase;

		private float checkInterval;

		private float nextCheckTime;

		private Vector3 lastPos;

		private float accumulatedGold;

		public ItemGoldenSneakers(ItemInventory itemInventoryRef)
		{
			//IL_0009: Expected O, but got I4
			base._002Ector((ItemInventory)0);
		}

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22939B3) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2293AFF) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Component, actually {'this' (function parameter, type Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations.ItemGoldenSneakers)}) and cannot be created as IL.");
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override bool HasOnHitEffectProc()
		{
			return 0 != 0;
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
	}
}
