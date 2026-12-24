using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemBobDead : ItemBase
	{
		private string damageSource;

		public const int maxGhosts = 80;

		private float unitsPerProjectile;

		private float minSpawnTime;

		private float nextCheckTime;

		private float accumulatedDistance;

		private Vector3 lastPos;

		protected override void OnInitOrAmountChanged()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22846E1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2284820) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Component, actually {'this' (function parameter, type Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations.ItemBobDead)}) and cannot be created as IL.");
		}

		private float GetDamage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2284AEB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SpawnGhost()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22849B6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private float GetDuration()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2284B68) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public ItemBobDead(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x227F5AD) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations.ItemBobDead)}) and cannot be created as IL.");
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

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2284C3D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
