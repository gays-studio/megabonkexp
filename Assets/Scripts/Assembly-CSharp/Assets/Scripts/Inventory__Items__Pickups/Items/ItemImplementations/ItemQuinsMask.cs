using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemQuinsMask : ItemBase
	{
		private float thornsPerAmount;

		private float baseRadius;

		private float radiusPerAmount;

		private float maxRadius;

		private float radius;

		private float damageSpreadMultiplier;

		private float procChance;

		private HashSet<string> damageSources;

		private DamageContainer procDc;

		public static string damageSource;

		private string aegisDamageSource;

		private int maxProcsPerTick;

		private int numProcsThisTick;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x229B6B9) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public ItemQuinsMask(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229B7B6) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x229B8AF) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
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

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x229BAC4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x229BE30) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229BE9D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		static ItemQuinsMask()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x229BF80) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'il2cppMethodInfo' (type System.Reflection.MethodInfo)}) and cannot be created as IL.");
		}
	}
}
