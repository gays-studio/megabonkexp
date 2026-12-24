using System;
using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Tools;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Hats;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Tomes;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Saves___Serialization.Progression.Achievements
{
	public static class AchievementTracker
	{
		private static float baseMovementSpeed;

		private static float noDamageTimer;

		private static bool hasTakenDamageThisRun;

		private static bool hasDealtDamageThisRun;

		private static int consecutiveIceCrystalCooks;

		private static int consecutiveMoldyCheeseCooks;

		private static int runChestsBought;

		private static bool hasSpawnedLuckTomeQuest;

		private static string a_tacticalGlasses;

		private static string a_bossBuster;

		private static string a_luckTome;

		private static string a_quinsMask;

		private static string a_roberto;

		private static string a_hatSheriff;

		private static string aegisDamageSource;

		private static int chargedShrines;

		private static int chargedShrinesNoInterruptions;

		private static int totalChargeShrines;

		private static string a_hatPot;

		private static string a_kevin;

		private static int numBoomboxes;

		private static string a_hatTophat;

		private static string a_hatTophatLong;

		public static void Init()
		{
			GameManager.A_RunStarted = (Action)Delegate.Combine(GameManager.A_RunStarted, new Action(OnRunStarted));
			GameManager.A_StageStarted = (Action)Delegate.Combine(GameManager.A_StageStarted, new Action(OnStageStarted));
			MyTime.A_Tick = (Action)Delegate.Combine(MyTime.A_Tick, new Action(OnTick));
			Enemy.A_EnemyDied = (Action<Enemy, DamageContainer>)Delegate.Combine(Enemy.A_EnemyDied, new Action<Enemy, DamageContainer>(OnEnemyDied));
			Enemy.A_Damage = (Action<Enemy, DamageContainer>)Delegate.Combine(Enemy.A_Damage, new Action<Enemy, DamageContainer>(OnEnemyDamaged));
			InteractableBossSpawner.A_BossDefeated = (Action<bool>)Delegate.Combine(InteractableBossSpawner.A_BossDefeated, new Action<bool>(OnStageBossDefeated));
			InteractableBossSpawner.A_NumBossesDefeated = (Action<int>)Delegate.Combine(InteractableBossSpawner.A_NumBossesDefeated, new Action<int>(OnStageBossDefeatedNum));
			FinalFightController.A_BossDefeated = (Action<bool>)Delegate.Combine(FinalFightController.A_BossDefeated, new Action<bool>(OnStageBossDefeated));
			FinalFightController.A_BossDefeatedTime = (Action<float>)Delegate.Combine(FinalFightController.A_BossDefeatedTime, new Action<float>(OnStageBossDefeatedInTime));
			InteractableChest.A_ChestBought = (Action)Delegate.Combine(InteractableChest.A_ChestBought, new Action(OnChestBought));
			ChargeShrine.A_Charged = (Action<bool>)Delegate.Combine(ChargeShrine.A_Charged, new Action<bool>(OnShrineCharged));
			ChargeShrine.A_ChargeShrineSpawned = (Action)Delegate.Combine(ChargeShrine.A_ChargeShrineSpawned, new Action(OnChargeShrineSpawned));
			InteractableMicrowave.A_Used = (Action<EItem>)Delegate.Combine(InteractableMicrowave.A_Used, new Action<EItem>(OnMicrowaveUsed));
			GraveyardBossRoom.A_BossDied = (Action)Delegate.Combine(GraveyardBossRoom.A_BossDied, new Action(OnGhostBossDied));
			PlayerStatsNew.A_StatUpdate = (Action<EStat>)Delegate.Combine(PlayerStatsNew.A_StatUpdate, new Action<EStat>(OnStatUpdate));
			WeaponInventory.A_WeaponAdded = (Action<WeaponBase>)Delegate.Combine(WeaponInventory.A_WeaponAdded, new Action<WeaponBase>(OnWeaponAddedOrUpgraded));
			TomeInventory.A_TomeUpgrade = (Action<ETome, EStat>)Delegate.Combine(TomeInventory.A_TomeUpgrade, new Action<ETome, EStat>(OnTomeAddedOrUpgraded));
			Pickup.A_PickupTriggered = (Action<Pickup>)Delegate.Combine(Pickup.A_PickupTriggered, new Action<Pickup>(OnPickupTriggered));
			ItemInventory.A_ItemAdded = (Action<EItem>)Delegate.Combine(ItemInventory.A_ItemAdded, new Action<EItem>(OnItemAdded));
			PlayerXp.A_LevelUp = (Action<int>)Delegate.Combine(PlayerXp.A_LevelUp, new Action<int>(OnLevelUp));
			MyPlayer.A_PlayerInventoryInitialized = (Action<PlayerInventory>)Delegate.Combine(MyPlayer.A_PlayerInventoryInitialized, new Action<PlayerInventory>(OnPLayerInventoryInited));
			PlayerHealth.A_TakeDamage = (Action<PlayerHealth, DamageContainer, bool>)Delegate.Combine(PlayerHealth.A_TakeDamage, new Action<PlayerHealth, DamageContainer, bool>(OnDamageTaken));
			MyAchievements.A_Unlocked = (Action<MyAchievement>)Delegate.Combine(MyAchievements.A_Unlocked, new Action<MyAchievement>(OnUnlock));
			UnlocksFooter.A_Purchased = (Action<UnlockableBase>)Delegate.Combine(UnlocksFooter.A_Purchased, new Action<UnlockableBase>(OnPurchased));
			SummonerController.A_FinalSwarmStarted = (Action)Delegate.Combine(SummonerController.A_FinalSwarmStarted, new Action(OnFinalSwarmStart));
			TrackStats.A_PotBroken = (Action)Delegate.Combine(TrackStats.A_PotBroken, new Action(OnPotBroken));
			DetectInteractables.A_Interacted = (Action<BaseInteractable, bool>)Delegate.Combine(DetectInteractables.A_Interacted, new Action<BaseInteractable, bool>(OnInteracted));
			InteractableCryptLeave.A_FirstDungeonCompleted = (Action<float>)Delegate.Combine(InteractableCryptLeave.A_FirstDungeonCompleted, new Action<float>(OnCryptSpeedrun));
			InteractablesStatus.A_InteractableUsed = (Action<string>)Delegate.Combine(InteractablesStatus.A_InteractableUsed, new Action<string>(OnInteractableUsedDebug));
			MainMenu.A_MenuOpened = (Action)Delegate.Combine(MainMenu.A_MenuOpened, new Action(OnMainMenuOpened));
			LateFixedUpdate.A_LateUpdate = (Action)Delegate.Combine(LateFixedUpdate.A_LateUpdate, new Action(OnLateFixedUpdate));
		}

		public static void Cleanup()
		{
			GameManager.A_RunStarted = (Action)Delegate.Remove(GameManager.A_RunStarted, new Action(OnRunStarted));
			MyTime.A_Tick = (Action)Delegate.Remove(MyTime.A_Tick, new Action(OnTick));
			Enemy.A_EnemyDied = (Action<Enemy, DamageContainer>)Delegate.Remove(Enemy.A_EnemyDied, new Action<Enemy, DamageContainer>(OnEnemyDied));
			Enemy.A_Damage = (Action<Enemy, DamageContainer>)Delegate.Remove(Enemy.A_Damage, new Action<Enemy, DamageContainer>(OnEnemyDamaged));
			InteractableBossSpawner.A_BossDefeated = (Action<bool>)Delegate.Remove(InteractableBossSpawner.A_BossDefeated, new Action<bool>(OnStageBossDefeated));
			InteractableBossSpawner.A_NumBossesDefeated = (Action<int>)Delegate.Remove(InteractableBossSpawner.A_NumBossesDefeated, new Action<int>(OnStageBossDefeatedNum));
			FinalFightController.A_BossDefeated = (Action<bool>)Delegate.Remove(FinalFightController.A_BossDefeated, new Action<bool>(OnStageBossDefeated));
			FinalFightController.A_BossDefeatedTime = (Action<float>)Delegate.Remove(FinalFightController.A_BossDefeatedTime, new Action<float>(OnStageBossDefeatedInTime));
			InteractableChest.A_ChestBought = (Action)Delegate.Remove(InteractableChest.A_ChestBought, new Action(OnChestBought));
			ChargeShrine.A_Charged = (Action<bool>)Delegate.Remove(ChargeShrine.A_Charged, new Action<bool>(OnShrineCharged));
			ChargeShrine.A_ChargeShrineSpawned = (Action)Delegate.Remove(ChargeShrine.A_ChargeShrineSpawned, new Action(OnChargeShrineSpawned));
			InteractableMicrowave.A_Used = (Action<EItem>)Delegate.Remove(InteractableMicrowave.A_Used, new Action<EItem>(OnMicrowaveUsed));
			GraveyardBossRoom.A_BossDied = (Action)Delegate.Remove(GraveyardBossRoom.A_BossDied, new Action(OnGhostBossDied));
			PlayerStatsNew.A_StatUpdate = (Action<EStat>)Delegate.Remove(PlayerStatsNew.A_StatUpdate, new Action<EStat>(OnStatUpdate));
			WeaponInventory.A_WeaponAdded = (Action<WeaponBase>)Delegate.Remove(WeaponInventory.A_WeaponAdded, new Action<WeaponBase>(OnWeaponAddedOrUpgraded));
			TomeInventory.A_TomeUpgrade = (Action<ETome, EStat>)Delegate.Remove(TomeInventory.A_TomeUpgrade, new Action<ETome, EStat>(OnTomeAddedOrUpgraded));
			Pickup.A_PickupTriggered = (Action<Pickup>)Delegate.Remove(Pickup.A_PickupTriggered, new Action<Pickup>(OnPickupTriggered));
			ItemInventory.A_ItemAdded = (Action<EItem>)Delegate.Remove(ItemInventory.A_ItemAdded, new Action<EItem>(OnItemAdded));
			PlayerHealth.A_TakeDamage = (Action<PlayerHealth, DamageContainer, bool>)Delegate.Remove(PlayerHealth.A_TakeDamage, new Action<PlayerHealth, DamageContainer, bool>(OnDamageTaken));
			PlayerXp.A_LevelUp = (Action<int>)Delegate.Remove(PlayerXp.A_LevelUp, new Action<int>(OnLevelUp));
			MyPlayer.A_PlayerInventoryInitialized = (Action<PlayerInventory>)Delegate.Remove(MyPlayer.A_PlayerInventoryInitialized, new Action<PlayerInventory>(OnPLayerInventoryInited));
			MyAchievements.A_Unlocked = (Action<MyAchievement>)Delegate.Remove(MyAchievements.A_Unlocked, new Action<MyAchievement>(OnUnlock));
			UnlocksFooter.A_Purchased = (Action<UnlockableBase>)Delegate.Remove(UnlocksFooter.A_Purchased, new Action<UnlockableBase>(OnPurchased));
			SummonerController.A_FinalSwarmStarted = (Action)Delegate.Remove(SummonerController.A_FinalSwarmStarted, new Action(OnFinalSwarmStart));
			TrackStats.A_PotBroken = (Action)Delegate.Remove(TrackStats.A_PotBroken, new Action(OnPotBroken));
			DetectInteractables.A_Interacted = (Action<BaseInteractable, bool>)Delegate.Remove(DetectInteractables.A_Interacted, new Action<BaseInteractable, bool>(OnInteracted));
			InteractableCryptLeave.A_FirstDungeonCompleted = (Action<float>)Delegate.Remove(InteractableCryptLeave.A_FirstDungeonCompleted, new Action<float>(OnCryptSpeedrun));
			InteractablesStatus.A_InteractableUsed = (Action<string>)Delegate.Remove(InteractablesStatus.A_InteractableUsed, new Action<string>(OnInteractableUsedDebug));
			MainMenu.A_MenuOpened = (Action)Delegate.Remove(MainMenu.A_MenuOpened, new Action(OnMainMenuOpened));
			LateFixedUpdate.A_LateUpdate = (Action)Delegate.Remove(LateFixedUpdate.A_LateUpdate, new Action(OnLateFixedUpdate));
		}

		private static void OnFinalSwarmStart()
		{
		}

		private static void OnRunStarted()
		{
			runChestsBought = 0;
			hasTakenDamageThisRun = false;
			hasDealtDamageThisRun = false;
			hasSpawnedLuckTomeQuest = false;
			chargedShrines = 0;
			chargedShrinesNoInterruptions = 0;
			totalChargeShrines = 0;
		}

		private static void OnStageStarted()
		{
			numBoomboxes = 0;
			consecutiveIceCrystalCooks = 0;
			consecutiveMoldyCheeseCooks = 0;
			if (!MyAchievements.IsAchievementDone("a_desert") && MapController.currentMap.eMap == EMap.Forest && MapController.GetStageIndex() == 1 && MyPlayer.Instance.character == ECharacter.Cl4nk)
			{
				MyAchievements.TryUnlock("a_desert");
			}
		}

		private static void OnPLayerInventoryInited(PlayerInventory inv)
		{
			baseMovementSpeed = inv.playerStats.GetStat(EStat.MoveSpeedMultiplier);
			noDamageTimer = 0f;
		}

		private static void OnStatUpdate(EStat stat)
		{
			if (PlayerStats.HasStats())
			{
				if (!MyAchievements.IsAchievementDone("a_chonkplate") && stat == EStat.MaxHealth && MyPlayer.Instance.inventory.playerHealth.maxHp >= MyAchievements.GetAchievementTargetValue("a_chonkplate"))
				{
					MyAchievements.TryUnlock("a_chonkplate");
				}
				if (!MyAchievements.IsAchievementDone("a_skuleg") && stat == EStat.Difficulty && PlayerStats.GetStat(EStat.Difficulty) * 100f >= (float)MyAchievements.GetAchievementTargetValue("a_skuleg"))
				{
					MyAchievements.TryUnlock("a_skuleg");
				}
			}
		}

		private static void OnTick()
		{
			if (GameManager.Instance == null)
			{
				return;
			}
			if (!MyAchievements.IsAchievementDone("a_aura") && GameManager.Instance.IsPlaying())
			{
				noDamageTimer += MyTime.fixedDeltaTime;
				if (noDamageTimer > 120f)
				{
					MyAchievements.TryUnlock("a_aura");
				}
			}
			if (!MyAchievements.IsAchievementDone("a_ghost") && MyTime.finalSwarmTimer >= (float)MyAchievements.GetAchievementTargetValue("a_ghost"))
			{
				MyAchievements.TryUnlock("a_ghost");
			}
			if (!MyAchievements.IsAchievementDone("a_bob") && MyTime.finalSwarmTimer >= (float)(MyAchievements.GetAchievementTargetValue("a_bob") * 60))
			{
				MyAchievements.TryUnlock("a_bob");
			}
			if (!MyAchievements.IsAchievementDone("a_soulHarvester") && MyTime.finalSwarmTimer >= (float)(MyAchievements.GetAchievementTargetValue("a_soulHarvester") * 60))
			{
				MyAchievements.TryUnlock("a_soulHarvester");
			}
			if (!MyAchievements.IsAchievementDone("a_kills5000") && RunStats.GetStat(EMyStat.kills) > 5000)
			{
				MyAchievements.TryUnlock("a_kills5000");
			}
		}

		private static void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
		{
			if (!MyAchievements.IsAchievementDone(a_tacticalGlasses) && enemy.IsBoss() && !enemy.IsStageBoss() && MyTime.time - enemy.spawnedAtTime <= (float)MyAchievements.GetAchievementTargetValue(a_tacticalGlasses))
			{
				MyAchievements.TryUnlock(a_tacticalGlasses);
			}
			if (!MyAchievements.IsAchievementDone(a_bossBuster) && enemy.IsStageBoss() && MyTime.time - enemy.spawnedAtTime <= (float)MyAchievements.GetAchievementTargetValue(a_bossBuster))
			{
				MyAchievements.TryUnlock(a_bossBuster);
			}
			if (!MyAchievements.IsAchievementDone(a_luckTome) && !hasSpawnedLuckTomeQuest && (float)MyRandom.random.NextDouble() <= MyAchievements.GetAchievementTargetValueFloat(a_luckTome) * 0.01f)
			{
				hasSpawnedLuckTomeQuest = true;
				EffectManager.Instance.TrySpawnLuckQuest(RaycastUtility.RayToGround(enemy.GetCenterPosition()) + Vector3.up * 2f);
			}
			if (!MyAchievements.IsAchievementDone(a_quinsMask) && MyPlayer.Instance.character == ECharacter.Athena && enemy.IsStageBoss() && deathSource.damageSource == aegisDamageSource)
			{
				MyAchievements.TryUnlock(a_quinsMask);
			}
			if (!MyAchievements.IsAchievementDone(a_roberto) && enemy.enemyData.enemyName == EEnemy.GhostInvincible)
			{
				MyAchievements.TryUnlock(a_roberto);
			}
			if (!MyAchievements.IsAchievementDone(a_hatSheriff) && MyPlayer.Instance.character == ECharacter.Cl4nk && enemy.IsBoss())
			{
				float num = MyTime.time - (enemy.spawnedAtTime + enemy.teleportTime);
				MyLogger.LogError("killed in time: " + num + "; teleportTime: " + enemy.teleportTime);
				if (num <= (float)MyAchievements.GetAchievementTargetValue(a_hatSheriff))
				{
					MyAchievements.TryUnlock(a_hatSheriff);
				}
			}
		}

		private static void OnStageBossDefeated(bool isOpeningPortal)
		{
			ECharacter character = MyPlayer.Instance.character;
			if (!MyAchievements.IsAchievementDone("a_cursedTome") && MyTime.runTimer <= (float)(MyAchievements.GetAchievementTargetValue("a_cursedTome") * 60))
			{
				MyAchievements.TryUnlock("a_cursedTome");
			}
			if (!MyAchievements.IsAchievementDone(AchievementGenerator.GetSkinAchievementName(character, ESkinType.Speedrun)) && MyTime.runTimer <= (float)AchievementGenerator.GetSkinAchValue(ESkinType.Speedrun) * 60f)
			{
				MyAchievements.TryUnlock(AchievementGenerator.GetSkinAchievementName(character, ESkinType.Speedrun));
			}
			if (!MyAchievements.IsAchievementDone(AchievementGenerator.GetSkinAchievementName(character, ESkinType.FinalBoss)) && MapController.IsFinalBossStage())
			{
				MyAchievements.TryUnlock(AchievementGenerator.GetSkinAchievementName(character, ESkinType.FinalBoss));
			}
			if (!MyAchievements.IsAchievementDone("a_clank") && MapController.currentMap.eMap == EMap.Forest && MapController.GetStageIndex() == 0)
			{
				MyAchievements.TryUnlock("a_clank");
			}
			if (!MyAchievements.IsAchievementDone("a_robinette") && MapController.currentMap.eMap == EMap.Forest && MapController.GetStageIndex() == 1)
			{
				MyAchievements.TryUnlock("a_robinette");
			}
			if (!MyAchievements.IsAchievementDone("a_chadwell") && MapController.currentMap.eMap == EMap.Forest && MapController.GetStageIndex() == 2)
			{
				MyAchievements.TryUnlock("a_chadwell");
			}
			if (!MyAchievements.IsAchievementDone("a_ninja") && MapController.currentMap.eMap == EMap.Desert && MapController.GetStageIndex() == 0)
			{
				MyAchievements.TryUnlock("a_ninja");
			}
			if (!MyAchievements.IsAchievementDone("a_vlad") && MapController.currentMap.eMap == EMap.Desert && MapController.GetStageIndex() == 1)
			{
				MyAchievements.TryUnlock("a_vlad");
			}
			if (!MyAchievements.IsAchievementDone("a_holyBook") && !hasTakenDamageThisRun)
			{
				MyAchievements.TryUnlock("a_holyBook");
			}
			if (!MyAchievements.IsAchievementDone("a_speedBoi") && GameManager.Instance.bossCurses >= MyAchievements.GetAchievementTargetValue("a_speedBoi"))
			{
				MyAchievements.TryUnlock("a_speedBoi");
			}
			if (!MyAchievements.IsAchievementDone("a_gamerGoggles") && MyPlayer.Instance.inventory.playerHealth.GetHpRatio() <= (float)MyAchievements.GetAchievementTargetValue("a_gamerGoggles") / 100f)
			{
				MyAchievements.TryUnlock("a_gamerGoggles");
			}
			if (!MyAchievements.IsAchievementDone("a_spaceNoodle") && character == ECharacter.TonyMcZoom && MapController.currentMap.eMap == EMap.Desert && MapController.GetStageIndex() == 1)
			{
				MyAchievements.TryUnlock("a_spaceNoodle");
			}
			if (!MyAchievements.IsAchievementDone("a_heroSword") && RunStats.GetStat(EMyStat.powerupsUsed) <= 0 && MyPlayer.Instance.inventory.itemInventory.items.Count <= 0 && chargedShrines <= 0)
			{
				MyAchievements.TryUnlock("a_heroSword");
			}
			if (!MyAchievements.IsAchievementDone("a_hatCheese") && MapController.IsFinalBossStage() && MyPlayer.Instance.character == ECharacter.Amog)
			{
				int amount = MyPlayer.Instance.inventory.itemInventory.GetAmount(EItem.MoldyCheese);
				int amount2 = MyPlayer.Instance.inventory.itemInventory.GetAmount(EItem.Snek);
				if (amount >= 8 && amount2 > 0)
				{
					MyAchievements.TryUnlock("a_hatCheese");
				}
			}
			if (!MyAchievements.IsAchievementDone("a_hatMedieval") && MapController.IsFinalBossStage() && MyPlayer.Instance.character == ECharacter.SirOofie && MapController.currentMap.eMap == EMap.Forest && MyPlayer.Instance.inventory.weaponInventory.GetWeaponLevel(EWeapon.HeroSword) > 0 && MyPlayer.Instance.inventory.weaponInventory.GetWeaponLevel(EWeapon.CorruptSword) > 0 && MyPlayer.Instance.inventory.weaponInventory.GetWeaponLevel(EWeapon.Scythe) > 0)
			{
				MyAchievements.TryUnlock("a_hatMedieval");
			}
		}

		private static void OnStageBossDefeatedInTime(float time)
		{
			if (!MyAchievements.IsAchievementDone("a_skin_megachadKevin") && MapController.IsFinalBossStage() && MyPlayer.Instance.character == ECharacter.Megachad && MapController.currentMap.eMap == EMap.Forest)
			{
				HatData currentHat = MyPlayer.Instance.playerRenderer.GetCurrentHat();
				if (currentHat != null && currentHat.eHat == EHat.Kevin && time <= (float)MyAchievements.GetAchievementTargetValue("a_skin_megachadKevin"))
				{
					MyAchievements.TryUnlock("a_skin_megachadKevin");
				}
			}
		}

		private static void OnStageBossDefeatedNum(int numBosses)
		{
			if (!MyAchievements.IsAchievementDone("a_hatHeadset") && MyPlayer.Instance.character == ECharacter.Ninja && MapController.currentMap.eMap == EMap.Desert && MapController.GetStageIndex() == 0 && numBosses - 1 >= MyAchievements.GetAchievementTargetValue("a_hatHeadset"))
			{
				MyAchievements.TryUnlock("a_hatHeadset");
			}
		}

		private static void OnDamageTaken(PlayerHealth ph, DamageContainer dc, bool brokeShield)
		{
			noDamageTimer = 0f;
			hasTakenDamageThisRun = true;
		}

		private static void OnEnemyDamaged(Enemy arg1, DamageContainer arg2)
		{
			hasDealtDamageThisRun = true;
		}

		private static void OnLevelUp(int level)
		{
			if (!MyAchievements.IsAchievementDone("a_armorTome") && level >= MyAchievements.GetAchievementTargetValue("a_armorTome") && MyPlayer.Instance.character == ECharacter.SirOofie)
			{
				MyAchievements.TryUnlock("a_armorTome");
			}
			if (!MyAchievements.IsAchievementDone("a_bloodyCleaver") && level >= MyAchievements.GetAchievementTargetValue("a_bloodyCleaver") && MyPlayer.Instance.character == ECharacter.Vlad)
			{
				MyAchievements.TryUnlock("a_bloodyCleaver");
			}
			if (!MyAchievements.IsAchievementDone("a_demonicSoul") && level >= MyAchievements.GetAchievementTargetValue("a_demonicSoul") && MyPlayer.Instance.character == ECharacter.Calcium)
			{
				MyAchievements.TryUnlock("a_demonicSoul");
			}
		}

		private static void OnChestBought()
		{
		}

		private static void OnShrineCharged(bool noChargeInterruption)
		{
			chargedShrines++;
			if (noChargeInterruption)
			{
				chargedShrinesNoInterruptions++;
			}
			if (chargedShrines >= totalChargeShrines && !MyAchievements.IsAchievementDone("a_suckyMagnet"))
			{
				MyAchievements.TryUnlock("a_suckyMagnet");
			}
			if (!MyAchievements.IsAchievementDone("a_chaosTome") && MapController.GetStageIndex() >= 2 && chargedShrinesNoInterruptions >= totalChargeShrines)
			{
				MyAchievements.TryUnlock("a_chaosTome");
			}
		}

		private static void OnChargeShrineSpawned()
		{
			totalChargeShrines++;
		}

		private static void OnMicrowaveUsed(EItem eItem)
		{
			if (!MyAchievements.IsAchievementDone("a_noelle"))
			{
				if (eItem == EItem.IceCrystal)
				{
					consecutiveIceCrystalCooks++;
					if (consecutiveIceCrystalCooks >= MyAchievements.GetAchievementTargetValue("a_noelle"))
					{
						MyAchievements.TryUnlock("a_noelle");
					}
				}
				else
				{
					consecutiveIceCrystalCooks = 0;
				}
			}
			if (!MyAchievements.IsAchievementDone("a_poisonGloves"))
			{
				if (eItem == EItem.MoldyCheese)
				{
					consecutiveMoldyCheeseCooks++;
					if (consecutiveMoldyCheeseCooks >= MyAchievements.GetAchievementTargetValue("a_poisonGloves"))
					{
						MyAchievements.TryUnlock("a_poisonGloves");
					}
				}
				else
				{
					consecutiveMoldyCheeseCooks = 0;
				}
			}
		}

		private static void OnGhostBossDied()
		{
			if (!MyAchievements.IsAchievementDone("a_scythe"))
			{
				MyAchievements.TryUnlock("a_scythe");
			}
			if (!MyAchievements.IsAchievementDone("a_hatSunglasses") && MyPlayer.Instance.character == ECharacter.Calcium && MyTime.stageTimer <= (float)MyAchievements.GetAchievementTargetValue("a_hatSunglasses"))
			{
				MyAchievements.TryUnlock("a_hatSunglasses");
			}
		}

		private static void OnWeaponAddedOrUpgraded(WeaponBase weapon)
		{
			if (MyPlayer.Instance == null || MyPlayer.Instance.inventory == null)
			{
				return;
			}
			if (!MyAchievements.IsAchievementDone("a_durationTome") && weapon.weaponData.eWeapon == EWeapon.Axe && weapon.level >= MyAchievements.GetAchievementTargetValue("a_durationTome"))
			{
				MyAchievements.TryUnlock("a_durationTome");
			}
			if (!MyAchievements.IsAchievementDone("a_wirelessDaggers") && weapon.weaponData.eWeapon == EWeapon.LightningStaff && weapon.level >= MyAchievements.GetAchievementTargetValue("a_wirelessDaggers"))
			{
				MyAchievements.TryUnlock("a_wirelessDaggers");
			}
			ECharacter character = MyPlayer.Instance.character;
			if (!MyAchievements.IsAchievementDone("a_wizardsHat") && character == ECharacter.Vlad && weapon.level > 40)
			{
				MyAchievements.TryUnlock("a_wizardsHat");
			}
			if (!MyAchievements.IsAchievementDone("a_hatMagic") && character == ECharacter.Fox)
			{
				int achievementTargetValue = MyAchievements.GetAchievementTargetValue("a_hatMagic");
				if (MyPlayer.Instance.inventory.weaponInventory.GetWeaponLevel(EWeapon.FireStaff) >= achievementTargetValue && MyPlayer.Instance.inventory.weaponInventory.GetWeaponLevel(EWeapon.LightningStaff) >= achievementTargetValue && MyPlayer.Instance.inventory.weaponInventory.GetWeaponLevel(EWeapon.BloodMagic) >= achievementTargetValue)
				{
					MyAchievements.TryUnlock("a_hatMagic");
				}
			}
		}

		private static void OnTomeAddedOrUpgraded(ETome eTome, EStat stat)
		{
			if (!MyAchievements.IsAchievementDone("a_turboSocks") && eTome == ETome.Agility && MyAchievements.CheckAchievementValue("a_turboSocks", MyPlayer.Instance.inventory.tomeInventory.GetTomeLevel(ETome.Agility)))
			{
				MyAchievements.TryUnlock("a_turboSocks");
			}
			if (!MyAchievements.IsAchievementDone("a_battery") && eTome == ETome.Cooldown && MyAchievements.CheckAchievementValue("a_battery", MyPlayer.Instance.inventory.tomeInventory.GetTomeLevel(ETome.Cooldown)))
			{
				MyAchievements.TryUnlock("a_battery");
			}
			if (!MyAchievements.IsAchievementDone("a_leechingCrystal") && eTome == ETome.Regeneration && MyAchievements.CheckAchievementValue("a_leechingCrystal", MyPlayer.Instance.inventory.tomeInventory.GetTomeLevel(ETome.Regeneration)))
			{
				MyAchievements.TryUnlock("a_leechingCrystal");
			}
			if (!MyAchievements.IsAchievementDone("a_echoShard") && eTome == ETome.Xp && MyAchievements.CheckAchievementValue("a_echoShard", MyPlayer.Instance.inventory.tomeInventory.GetTomeLevel(ETome.Xp)))
			{
				MyAchievements.TryUnlock("a_echoShard");
			}
			if (!MyAchievements.IsAchievementDone("a_turboSkates") && (eTome == ETome.Agility || eTome == ETome.Cooldown))
			{
				float num = MyAchievements.GetAchievementTargetValue("a_turboSkates");
				if ((float)MyPlayer.Instance.inventory.tomeInventory.GetTomeLevel(ETome.Agility) >= num && (float)MyPlayer.Instance.inventory.tomeInventory.GetTomeLevel(ETome.Cooldown) >= num)
				{
					MyAchievements.TryUnlock("a_turboSkates");
				}
			}
			if (!MyAchievements.IsAchievementDone("a_shatteredKnowledge") && eTome == ETome.Attraction && MyAchievements.CheckAchievementValue("a_shatteredKnowledge", MyPlayer.Instance.inventory.tomeInventory.GetTomeLevel(ETome.Attraction)))
			{
				MyAchievements.TryUnlock("a_shatteredKnowledge");
			}
			if (!MyAchievements.IsAchievementDone("a_sniperRifle") && eTome == ETome.Precision && MyAchievements.CheckAchievementValue("a_sniperRifle", MyPlayer.Instance.inventory.tomeInventory.GetTomeLevel(ETome.Precision)))
			{
				MyAchievements.TryUnlock("a_sniperRifle");
			}
			if (!MyAchievements.IsAchievementDone("a_bloodMagic") && eTome == ETome.Blood && MyAchievements.CheckAchievementValue("a_bloodMagic", MyPlayer.Instance.inventory.tomeInventory.GetTomeLevel(ETome.Blood)))
			{
				MyAchievements.TryUnlock("a_bloodMagic");
			}
			if (!MyAchievements.IsAchievementDone("a_blackHole") && eTome == ETome.Knockback && MyAchievements.CheckAchievementValue("a_blackHole", MyPlayer.Instance.inventory.tomeInventory.GetTomeLevel(ETome.Knockback)))
			{
				MyAchievements.TryUnlock("a_blackHole");
			}
			if (!MyAchievements.IsAchievementDone("a_dice") && eTome == ETome.Luck && MyAchievements.CheckAchievementValue("a_dice", MyPlayer.Instance.inventory.tomeInventory.GetTomeLevel(ETome.Luck)))
			{
				MyAchievements.TryUnlock("a_dice");
			}
			if (!MyAchievements.IsAchievementDone("a_corruptedSword") && eTome == ETome.Cursed && MyTime.runTimer <= 600f && MyAchievements.CheckAchievementValue("a_corruptedSword", MyPlayer.Instance.inventory.tomeInventory.GetTomeLevel(ETome.Cursed)))
			{
				MyAchievements.TryUnlock("a_corruptedSword");
			}
			if (!MyAchievements.IsAchievementDone("a_megachad") && eTome == ETome.Damage && MyAchievements.CheckAchievementValue("a_megachad", MyPlayer.Instance.inventory.tomeInventory.GetTomeLevel(ETome.Damage)))
			{
				MyAchievements.TryUnlock("a_megachad");
			}
			if (!MyAchievements.IsAchievementDone("a_athena") && eTome == ETome.Thorns && MyAchievements.CheckAchievementValue("a_athena", MyPlayer.Instance.inventory.tomeInventory.GetTomeLevel(ETome.Thorns)))
			{
				MyAchievements.TryUnlock("a_athena");
			}
			if (!MyAchievements.IsAchievementDone("a_cursedGloves") && eTome == ETome.Cursed && MyAchievements.CheckAchievementValue("a_cursedGloves", MyPlayer.Instance.inventory.tomeInventory.GetTomeLevel(ETome.Cursed)))
			{
				MyAchievements.TryUnlock("a_cursedGloves");
			}
		}

		private static void OnItemAdded(EItem item)
		{
			if (!MyAchievements.IsAchievementDone(a_kevin) && item == EItem.LeechingCrystal && MyPlayer.Instance.inventory.itemInventory.GetAmount(EItem.LeechingCrystal) >= MyAchievements.GetAchievementTargetValue(a_kevin))
			{
				MyAchievements.TryUnlock(a_kevin);
			}
			if (!MyAchievements.IsAchievementDone(a_hatPot) && item == EItem.Pot && MyPlayer.Instance.character == ECharacter.Roberto && MyPlayer.Instance.inventory.itemInventory.GetAmount(EItem.Pot) >= MyAchievements.GetAchievementTargetValue(a_hatPot))
			{
				MyAchievements.TryUnlock(a_hatPot);
			}
		}

		private static void OnPickupTriggered(Pickup pickup)
		{
		}

		private static void OnPotBroken()
		{
			if (!MyAchievements.IsAchievementDone("a_xpTome") && RunStats.GetStat("potsBroken") >= MyAchievements.GetAchievementTargetValue("a_xpTome"))
			{
				MyAchievements.TryUnlock("a_xpTome");
			}
		}

		private static void OnInteracted(BaseInteractable interactable, bool success)
		{
			if (interactable is null)
			{
				return;
			}
			if (interactable is InteractableTumbleWeed && success)
			{
				if (!MyAchievements.IsAchievementDone("a_katana") && MapController.GetStageIndex() == 0 && UnityEngine.Random.Range(0f, 1f) <= (float)MyAchievements.GetAchievementTargetValue("a_katana") / 100f)
				{
					EffectManager.Instance.TrySpawnKatanaQuest(RaycastUtility.RayToGround(interactable.transform.position) + Vector3.up * 2f);
				}
				if (!MyAchievements.IsAchievementDone("a_shotgun") && MapController.GetStageIndex() == 1 && UnityEngine.Random.Range(0f, 1f) <= (float)MyAchievements.GetAchievementTargetValue("a_shotgun") / 100f)
				{
					EffectManager.Instance.TrySpawnShotgunQuest(RaycastUtility.RayToGround(interactable.transform.position) + Vector3.up * 2f);
				}
			}
			if (interactable is InteractableBoombox && success && !MyAchievements.IsAchievementDone("a_boombox"))
			{
				numBoomboxes++;
				if (numBoomboxes >= MyAchievements.GetAchievementTargetValue("a_boombox"))
				{
					MyAchievements.TryUnlock("a_boombox");
				}
			}
		}

		private static void OnCryptSpeedrun(float cryptTime)
		{
			if (RsgController.isCurrentMapRandomSeed)
			{
				string skinAchievementName = AchievementGenerator.GetSkinAchievementName(MyPlayer.Instance.character, ESkinType.Crypt);
				if (!MyAchievements.IsAchievementDone(skinAchievementName) && cryptTime <= (float)MyAchievements.GetAchievementTargetValue(skinAchievementName))
				{
					MyAchievements.TryUnlock(skinAchievementName);
				}
			}
		}

		private static void OnInteractableUsedDebug(string debugName)
		{
			CheckPotUnlock(debugName);
			CheckPumpkinUnlock(debugName);
		}

		private static void OnMainMenuOpened()
		{
			CheckCrownAchievement();
		}

		private static void CheckPotUnlock(string debugName)
		{
			if (GameManager.Instance.isCrypt && GameManager.Instance.cryptIndex == 0 && RsgController.isCurrentMapRandomSeed && !ChallengesTracker.HasChallengeModifier("no_items") && (debugName == InteractableChest.debugNameCrypt || debugName == InteractablePot.debugNameCrypt) && InteractablesStatus.interactablesByName.TryGetValue(InteractableChest.debugNameCrypt, out var value) && InteractablesStatus.interactablesByName.TryGetValue(InteractablePot.debugNameCrypt, out var value2) && value.IsDone() && value2.IsDone())
			{
				MyAchievements.TryUnlock("a_potSteel");
			}
		}

		private static void CheckPumpkinUnlock(string debugName)
		{
			if (MyPlayer.Instance.character == ECharacter.Roberto && debugName == InteractablePot.debugGraveyardName && InteractablesStatus.interactablesByName.TryGetValue(InteractablePot.debugGraveyardName, out var value) && InteractablesStatus.interactablesByName.TryGetValue(InteractablePot.debugGraveyardName, out var value2) && value.IsDone() && value2.IsDone())
			{
				MyAchievements.TryUnlock("a_pumpkin");
			}
		}

		private static void OnUnlock(MyAchievement achUnlocked)
		{
			if (MyAchievements.IsAchievementDone("a_allQuests"))
			{
				return;
			}
			foreach (MyAchievement unsortedAchievement in DataManager.Instance.unsortedAchievements)
			{
				if (!MyAchievements.IsAchievementDone(unsortedAchievement.internalName) && unsortedAchievement.internalName != "a_allQuests")
				{
					return;
				}
			}
			MyAchievements.TryUnlock("a_allQuests");
		}

		private static void OnPurchased(UnlockableBase unlockable)
		{
			if (MyAchievements.IsAchievementDone("a_unlockEverything"))
			{
				return;
			}
			foreach (UnlockableBase item in DataManager.Instance.GetAllPurchasable())
			{
				if (!(item == null) && item.isEnabled && !MyAchievements.IsPurchased(item))
				{
					return;
				}
			}
			MyAchievements.TryUnlock("a_unlockEverything");
		}

		public static void CheckCrownAchievement()
		{
			if (MyAchievements.IsAchievementDone("a_hatCrown"))
			{
				return;
			}
			foreach (ECharacter value in Enum.GetValues(typeof(ECharacter)))
			{
				if (!SaveManager.Instance.progression.GetCharacterProgression(value).HasStar())
				{
					return;
				}
			}
			MyAchievements.TryUnlock("a_hatCrown");
		}

		private static void OnLateFixedUpdate()
		{
			if (!(GameManager.Instance == null) && !(MapController.currentMap == null) && MapController.currentMap.eMap == EMap.Forest)
			{
				if (!MyAchievements.IsAchievementDone(a_hatTophat) && RunStats.GetStat(EMyStat.kills) >= MyAchievements.GetAchievementTargetValue(a_hatTophat))
				{
					MyAchievements.TryUnlock(a_hatTophat);
				}
				if (!MyAchievements.IsAchievementDone(a_hatTophatLong) && RunStats.GetStat(EMyStat.kills) >= MyAchievements.GetAchievementTargetValue(a_hatTophatLong))
				{
					MyAchievements.TryUnlock(a_hatTophatLong);
				}
			}
		}

		static AchievementTracker()
		{
			hasSpawnedLuckTomeQuest = false;
			a_tacticalGlasses = "a_tacticalGlasses";
			a_bossBuster = "a_bossBuster";
			a_luckTome = "a_luckTome";
			a_quinsMask = "a_quinsMask";
			a_roberto = "a_roberto";
			a_hatSheriff = "a_hatSheriff";
			aegisDamageSource = EWeapon.Aegis.ToString();
			a_hatPot = "a_hatPot";
			a_kevin = "a_kevin";
			a_hatTophat = "a_hatTophat";
			a_hatTophatLong = "a_hatTophatLong";
		}
	}
}
