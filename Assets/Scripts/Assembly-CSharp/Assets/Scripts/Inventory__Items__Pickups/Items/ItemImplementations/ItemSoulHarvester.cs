using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemSoulHarvester : ItemBase
	{
		private string damageSource;

		public const int maxProjectiles = 100;

		private int numProjectiles;

		private float damageMultiplier;

		private float range;

		private Dictionary<GameObject, ItemProjectile> projectileLookup;

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229E5E3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229E713) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		protected override void OnInitOrAmountChanged()
		{
		}

		private float GetDamage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x229E801) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnEnemyDied(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x229E889) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SpawnProjectile(Vector3 pos)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x229E91A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Tick()
		{
		}

		public ItemSoulHarvester(ItemInventory itemInventoryRef) : base(itemInventoryRef)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x229EC5A) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations.ItemSoulHarvester)}) and cannot be created as IL.");
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override bool HasOnHitEffectProc()
		{
			return 0 != 0;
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
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x229ED6D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
