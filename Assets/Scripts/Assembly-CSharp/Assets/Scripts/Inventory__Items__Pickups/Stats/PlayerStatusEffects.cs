using System;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
	public class PlayerStatusEffects
	{
		public Dictionary<EStatusEffect, StatusEffect> statusEffects;

		public static Action<EStat> A_StatusModifiedStat;

		public static Action<EStatusEffect, bool> A_StatusEffectAdded;

		public static Action<EStatusEffect> A_StatusEffectRemoved;

		public const string poisonEffectName = "Poison";

		public const string bleedEffectName = "Bleed";

		private float nextBleedTime;

		private float bleedInterval;

		private float nextPoisonTime;

		private float poisonInterval;

		public PlayerStatusEffects()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2277888) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2277AB6) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void Tick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2277CFB) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void AddNewEffect(StatusEffect statusEffect, float statusLengthTime)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2278B06) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void RemoveStatusEffect(EStatusEffect eStatusEffect)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2278138) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void RemoveAllStatusEffects()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2278D2B) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public bool HasStatusEffect(EStatusEffect effect)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2278E6F) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void TestPickup(EPickup ePickup)
		{
			OnPickupTriggered(ePickup);
		}

		private void OnPickupTriggered(Pickup pickup)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22795A4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void SlowPlayer(float time)
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x227964E) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}

		public void FreezePlayer(float time)
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x22798BE) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}

		public void BleedPlayer(float duration)
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x2279A94) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}

		public void PoisonPlayer(float duration)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2279BE2) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public void BossPoisonPlayer(float duration)
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x2279E94) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}

		private void OnPickupTriggered(EPickup ePickup)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2278EE2) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		private void OnLevelupScreenDone()
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x227A0C9) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}

		private void TickEffects()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2278299) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
