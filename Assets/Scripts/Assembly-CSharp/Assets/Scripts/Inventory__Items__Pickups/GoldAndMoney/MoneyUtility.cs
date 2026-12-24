using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney
{
	public class MoneyUtility
	{
		public static int[] moneyTiers;

		private const float spawnInterval = 60f;

		private static float nextSilverSpawnTime;

		private static List<int> coins;

		private static Dictionary<GameObject, MoneyFlying> flyingMoneyDict;

		private static MoneyFlying lastSpawnedMoney;

		private static int chestBasePrice;

		private static int priceIncreasePerChest;

		private static int priceIncreasePerChestOver10;

		private static int priceIncreasePerChestOver20;

		private static int priceIncreasePerChestOver30;

		private static int priceIncreasePerChestOver40;

		private static int priceIncreasePerChestOver50;

		private static float chestPriceIncrease;

		private static int chestsPurchased;

		private static float bigPotMultiplier;

		private static float potMoneyFractionOfChest;

		public static Action A_ChestPriceIncreased;

		public static void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22A37ED) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22A3A5D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A3C5A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void CheckSilver(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A40FC) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void SpawnSilver(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A41D7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void SpawnSilver(Vector3 pos)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A425E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void SpawnSilverNoTimerImpact(int amount, Vector3 pos)
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x22A44CD) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnNewRun()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A464B) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private static void OnNewStage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A46AB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static List<int> Exchange(int amount)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A4765) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void SpawnMoney(int amount, Vector3 pos)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22930B7) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static int GetChestPrice()
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x22A31EF) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static int GetShadyguyPrice()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x22A49CA) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
		}

		public static int GetItemPriceShadyGuy(EItemRarity rarity)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A4BC1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static int GetPotMoney(bool isBig)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A4D99) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void IncreaseChestPrice()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A2F6A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static MoneyUtility()
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x22A5077) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}
	}
}
