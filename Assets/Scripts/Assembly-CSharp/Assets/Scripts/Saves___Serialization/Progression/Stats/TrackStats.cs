using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;
using Inventory__Items__Pickups.Xp_and_Levels;

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{
	public static class TrackStats
	{
		public static Action A_PotBroken;

		private static string minesWeaponDamageSource;

		private static string tornadoDamageSource;

		private static HashSet<EPickup> nonPowerupPickups;

		private static Dictionary<EMyStat, string> statStrings;

		public static void Init()
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x223231C) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		public static void Cleanup()
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x223859C) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		private static void AddValue(EMyStat stat, int value)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2239620) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void AddValue(string statKey, int value)
		{
			//IL_0007: Expected F4, but got I4
			MyStats.AddValue(statKey, value);
			RunStats.AddValue(statKey, value);
		}

		private static void OnGoldChange(PlayerInventory inv, int amount)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223985D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnSilverChange(int change)
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x22398D1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22399C8) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private static void OnEnemyDamage(Enemy enemy, DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223A433) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnChestOpened()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223A49B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnItemAdded(EItem eItem)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223A50B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnXpAdded(PlayerXp playerXp, int amount)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223A57D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnAchievementUnlocked(MyAchievement ach)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x223A6A4) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'ach' (function parameter, type Assets.Scripts.Saves___Serialization.Progression.Achievements.MyAchievement)}) and cannot be created as IL.");
		}

		private static void OnUnlockPurchased(UnlockableBase unlock)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x223AB9B) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'unlock' (function parameter, type Assets.Scripts.Saves___Serialization.Progression.Achievements.UnlockableBase)}) and cannot be created as IL.");
		}

		private static void OnProjectileSpawned(ProjectileBase projectileBase)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223AC9B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnInteracted(BaseInteractable interactable, bool success)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223AD30) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnShrineCharged(bool notInterrupted)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x223AE77) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private static void OnChallengeShrineCompleted()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223AFDB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnChestBought()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223B04B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnShadyGuyUsed(InteractableShadyGuy shadyGuy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223B0C3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnPlayerTakeDamage(PlayerHealth ph, DamageContainer dc, bool brokeShield)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223B1B1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnEvade(Enemy attacker)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223B27B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnLifestealHealing(int amount)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223B2ED) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnDead()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223B35B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnIcecubeFreezeEnemy()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223B3CB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnPickup(Pickup pickup)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223B441) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnMicrowaveExploded()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223B50B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnPunchedByKevin(int times)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223B57D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static string GetStatString(EMyStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2235F82) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public static string GetCharacterRunsString(ECharacter character)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x223B622) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		static TrackStats()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x223B6E4) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'il2cppMethodInfo' (type System.Reflection.MethodInfo)}) and cannot be created as IL.");
		}
	}
}
