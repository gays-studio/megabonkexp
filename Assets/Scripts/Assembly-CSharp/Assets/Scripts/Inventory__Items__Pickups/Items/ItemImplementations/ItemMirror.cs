using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemMirror : ItemBase
	{
		public static Action<bool> A_MirrorReady;

		public float cooldown;

		private float minCooldown;

		private float damageMultiplier;

		private float damagePerAmount;

		private float lastReflectedTime;

		private bool canReflect;

		private string damageSource;

		private DamageContainer reuseDc;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2298D4B) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2298E03) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2298F3F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2299063) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool IsReady()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22990E3) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		private bool ReflectDamage(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2299200) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnCheckStopDamage(DamageContainer dc, bool shieldDamage)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2299C25) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public ItemMirror(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2299CCD) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations.ItemMirror)}) and cannot be created as IL.");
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
