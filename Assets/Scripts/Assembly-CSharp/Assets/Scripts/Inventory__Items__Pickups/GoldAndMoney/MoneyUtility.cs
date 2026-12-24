using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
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
			Enemy.A_EnemyDied += OnEnemyDied;
			GameManager.A_RunStarted += OnNewRun;
			GameManager.A_StageStarted += OnNewStage;
		}

		public static void Cleanup()
		{
			Enemy.A_EnemyDied -= OnEnemyDied;
			GameManager.A_RunStarted -= OnNewRun;
			GameManager.A_StageStarted -= OnNewStage;
		}

		private static void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
		{
			CheckSilver(enemy);
			int num = enemy.GetMoney();
			if (MyPlayer.Instance.inventory.itemInventory.items.ContainsKey(EItem.GoldenGlove))
			{
				num += ((ItemGoldenGlove)MyPlayer.Instance.inventory.itemInventory.items[EItem.GoldenGlove]).GetExtraGold();
			}
			if (GameManager.Instance.GetPlayerInventory().statusEffects.HasStatusEffect(EStatusEffect.Stonks))
			{
				num = Mathf.RoundToInt((float)num * PowerupConstants.GetStonksMultiplier());
			}
			SpawnMoney(num, enemy.GetCenterPosition());
		}

		private static void CheckSilver(Enemy enemy)
		{
			if (MyTime.time > nextSilverSpawnTime)
			{
				SpawnSilver(enemy);
			}
		}

		private static void SpawnSilver(Enemy enemy)
		{
			SpawnSilver(enemy.GetCenterPosition());
		}

		public static void SpawnSilver(Vector3 pos)
		{
			GameObject gameObject = PoolManager.Instance.silverPool.Get();
			if ((UnityEngine.Object)gameObject != null)
			{
				gameObject.transform.position = pos;
				gameObject.gameObject.SetActive(true);
				gameObject.GetComponent<SilverFlying>().Set(pos);
			}
			float stat = PlayerStats.GetStat(EStat.SilverIncreaseMultiplier);
			nextSilverSpawnTime = MyTime.time + 60f / stat;
		}

		public static void SpawnSilverNoTimerImpact(int amount, Vector3 pos)
		{
			for (int i = 0; i < amount; i++)
			{
				GameObject gameObject = PoolManager.Instance.silverPool.Get();
				if ((UnityEngine.Object)gameObject != null)
				{
					gameObject.transform.position = pos;
					gameObject.gameObject.SetActive(true);
					gameObject.GetComponent<SilverFlying>().Set(pos);
				}
			}
		}

		private static void OnNewRun()
		{
			chestsPurchased = 0;
			flyingMoneyDict.Clear();
			lastSpawnedMoney = null;
		}

		private static void OnNewStage()
		{
			flyingMoneyDict.Clear();
			lastSpawnedMoney = null;
		}

		public static List<int> Exchange(int amount)
		{
			coins.Clear();
			for (int i = 0; i < moneyTiers.Length; i++)
			{
				while (amount >= moneyTiers[i])
				{
					coins.Add(moneyTiers[i]);
					amount -= moneyTiers[i];
				}
			}
			return coins;
		}

		public static void SpawnMoney(int amount, Vector3 pos)
		{
			coins = Exchange(amount);
			foreach (int coin in coins)
			{
				GameObject gameObject = PoolManager.Instance.goldPool.Get();
				if ((UnityEngine.Object)gameObject != null)
				{
					if (!flyingMoneyDict.ContainsKey(gameObject))
					{
						MoneyFlying component = gameObject.GetComponent<MoneyFlying>();
						if (!((UnityEngine.Object)component != null))
						{
							continue;
						}
						flyingMoneyDict.Add(gameObject, component);
					}
					flyingMoneyDict[gameObject].Set(coin, pos);
					lastSpawnedMoney = flyingMoneyDict[gameObject];
				}
				else if ((UnityEngine.Object)lastSpawnedMoney != null)
				{
					lastSpawnedMoney.AddValue(coin);
				}
				else
				{
					MyPlayer.Instance.inventory.ChangeGold(coin);
				}
			}
		}

		public static int GetChestPrice()
		{
			float num = Mathf.Pow(chestPriceIncrease, chestsPurchased);
			int num2 = chestsPurchased * priceIncreasePerChest;
			if (chestsPurchased > 10)
			{
				num2 += priceIncreasePerChestOver10 * (chestsPurchased - 10);
			}
			if (chestsPurchased > 20)
			{
				num2 += priceIncreasePerChestOver20 * (chestsPurchased - 20);
			}
			if (chestsPurchased > 30)
			{
				num2 += priceIncreasePerChestOver30 * (chestsPurchased - 30);
			}
			if (chestsPurchased > 40)
			{
				num2 += priceIncreasePerChestOver40 * (chestsPurchased - 30);
			}
			if (chestsPurchased > 50)
			{
				num2 += priceIncreasePerChestOver50 * (chestsPurchased - 30);
			}
			float num3 = (float)chestBasePrice * num + (float)num2;
			return Mathf.RoundToInt(num3 * PlayerStats.GetStat(EStat.ChestPriceMultiplier));
		}

		public static int GetShadyguyPrice()
		{
			float num = Mathf.Pow(chestPriceIncrease, (float)chestsPurchased * 0.65f);
			float num2 = (float)chestBasePrice * num * (float)(MapController.index + 1);
			return Mathf.RoundToInt(num2 * PlayerStats.GetStat(EStat.ChestPriceMultiplier));
		}

		public static int GetItemPriceShadyGuy(EItemRarity rarity)
		{
			int shadyguyPrice = GetShadyguyPrice();
			float num = 1f;
			switch (rarity)
			{
			case EItemRarity.Rare:
				num = 2f;
				break;
			case EItemRarity.Epic:
				num = 4f;
				break;
			case EItemRarity.Legendary:
				num = 8f;
				break;
			}
			return Mathf.RoundToInt((float)shadyguyPrice * num);
		}

		public static int GetPotMoney(bool isBig)
		{
			float num = (isBig ? bigPotMultiplier : 1f);
			float num2 = Mathf.Clamp((float)GetChestPrice() * potMoneyFractionOfChest, 0f, 1000f);
			if (MyPlayer.Instance.inventory.itemInventory.GetItem(EItem.Pumpkin) is ItemPumpkin itemPumpkin)
			{
				num *= itemPumpkin.GetRewardMultiplier();
			}
			return Mathf.RoundToInt(num2 * num);
		}

		public static void IncreaseChestPrice()
		{
			chestsPurchased++;
			A_ChestPriceIncreased?.Invoke();
		}

		static MoneyUtility()
		{
			moneyTiers = new int[3] { 20, 5, 1 };
			nextSilverSpawnTime = 60f;
			coins = new List<int>();
			flyingMoneyDict = new Dictionary<GameObject, MoneyFlying>();
			chestBasePrice = 30;
			priceIncreasePerChest = 35;
			priceIncreasePerChestOver10 = 300;
			priceIncreasePerChestOver20 = 550;
			priceIncreasePerChestOver30 = 1200;
			priceIncreasePerChestOver40 = 2400;
			priceIncreasePerChestOver50 = 4500;
			chestPriceIncrease = 1.22f;
			bigPotMultiplier = 2f;
			potMoneyFractionOfChest = 0.3f;
		}
	}
}
