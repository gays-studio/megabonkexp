using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemGlovesLightning : ItemBase
	{
		public float readyAtTime;

		private float cooldown;

		private float baseDamageMultiplier;

		private float baseRadius;

		private static string damageSource;

		private DamageContainer reuseDc;

		private EffectPlayer fx;

		public ItemGlovesLightning(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2290E75) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2290FC4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		private float GetDamage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22914E0) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229156D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		protected override void OnInitOrAmountChanged()
		{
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

		static ItemGlovesLightning()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22916A0) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'il2cppMethodInfo' (type System.Reflection.MethodInfo)}) and cannot be created as IL.");
		}
	}
}
