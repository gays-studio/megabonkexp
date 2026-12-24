using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemGlovesBlood : ItemBase
	{
		public float readyAtTime;

		private float cooldown;

		private float baseDamageMultiplier;

		private float baseRadius;

		private float healPercentage;

		private static string damageSource;

		private DamageContainer reuseDc;

		private EffectPlayer fx;

		public ItemGlovesBlood(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x228F992) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x228FAF4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		private float GetDamage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2290190) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2290239) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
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

		static ItemGlovesBlood()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22903C0) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'il2cppMethodInfo' (type System.Reflection.MethodInfo)}) and cannot be created as IL.");
		}
	}
}
