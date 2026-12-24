using System;
using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Game.MapGeneration.MapEvents;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.Progression;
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
			RunStats.Init();
			Enemy.A_EnemyDied = (Action<Enemy, DamageContainer>)Delegate.Combine(Enemy.A_EnemyDied, new Action<Enemy, DamageContainer>(OnEnemyDied));
			Enemy.A_Damage = (Action<Enemy, DamageContainer>)Delegate.Combine(Enemy.A_Damage, new Action<Enemy, DamageContainer>(OnEnemyDamage));
			PlayerInventory.A_GoldChange = (Action<PlayerInventory, int>)Delegate.Combine(PlayerInventory.A_GoldChange, new Action<PlayerInventory, int>(OnGoldChange));
			ProgressionSaveFile.A_SilverChanged = (Action<int>)Delegate.Combine(ProgressionSaveFile.A_SilverChanged, new Action<int>(OnSilverChange));
			ChestWindowUi.A_Close = (Action)Delegate.Combine(ChestWindowUi.A_Close, new Action(OnChestOpened));
			ItemInventory.A_ItemAdded = (Action<EItem>)Delegate.Combine(ItemInventory.A_ItemAdded, new Action<EItem>(OnItemAdded));
			MyAchievements.A_Unlocked = (Action<MyAchievement>)Delegate.Combine(MyAchievements.A_Unlocked, new Action<MyAchievement>(OnAchievementUnlocked));
			ProgressionSaveFile.A_UnlockablePurchased = (Action<UnlockableBase>)Delegate.Combine(ProgressionSaveFile.A_UnlockablePurchased, new Action<UnlockableBase>(OnUnlockPurchased));
			WeaponAttack.A_SpawnedProjectileSuccessfully = (Action<ProjectileBase>)Delegate.Combine(WeaponAttack.A_SpawnedProjectileSuccessfully, new Action<ProjectileBase>(OnProjectileSpawned));
			DetectInteractables.A_Interacted = (Action<BaseInteractable, bool>)Delegate.Combine(DetectInteractables.A_Interacted, new Action<BaseInteractable, bool>(OnInteracted));
			ChargeShrine.A_Charged = (Action<bool>)Delegate.Combine(ChargeShrine.A_Charged, new Action<bool>(OnShrineCharged));
			InteractableShrineChallenge.A_Completed = (Action)Delegate.Combine(InteractableShrineChallenge.A_Completed, new Action(OnChallengeShrineCompleted));
			InteractableChest.A_ChestBought = (Action)Delegate.Combine(InteractableChest.A_ChestBought, new Action(OnChestBought));
			InteractableShadyGuy.A_ShadyGuyDone = (Action<InteractableShadyGuy>)Delegate.Combine(InteractableShadyGuy.A_ShadyGuyDone, new Action<InteractableShadyGuy>(OnShadyGuyUsed));
			ItemIceCube.A_FreezeEnemy = (Action)Delegate.Combine(ItemIceCube.A_FreezeEnemy, new Action(OnIcecubeFreezeEnemy));
			PlayerXp.A_XpAdded = (Action<PlayerXp, int>)Delegate.Combine(PlayerXp.A_XpAdded, new Action<PlayerXp, int>(OnXpAdded));
			PlayerHealth.A_TakeDamage = (Action<PlayerHealth, DamageContainer, bool>)Delegate.Combine(PlayerHealth.A_TakeDamage, new Action<PlayerHealth, DamageContainer, bool>(OnPlayerTakeDamage));
			PlayerHealth.A_Evaded = (Action<Enemy>)Delegate.Combine(PlayerHealth.A_Evaded, new Action<Enemy>(OnEvade));
			PlayerHealth.A_LifestealHealing = (Action<int>)Delegate.Combine(PlayerHealth.A_LifestealHealing, new Action<int>(OnLifestealHealing));
			PlayerHealth.A_Died = (Action)Delegate.Combine(PlayerHealth.A_Died, new Action(OnDead));
			Pickup.A_PickupTriggered = (Action<Pickup>)Delegate.Combine(Pickup.A_PickupTriggered, new Action<Pickup>(OnPickup));
			InteractableMicrowave.A_Exploded = (Action)Delegate.Combine(InteractableMicrowave.A_Exploded, new Action(OnMicrowaveExploded));
			ItemKevin.A_PunchedByKevin = (Action<int>)Delegate.Combine(ItemKevin.A_PunchedByKevin, new Action<int>(OnPunchedByKevin));
		}

		public static void Cleanup()
		{
			RunStats.Cleanup();
			Enemy.A_EnemyDied = (Action<Enemy, DamageContainer>)Delegate.Remove(Enemy.A_EnemyDied, new Action<Enemy, DamageContainer>(OnEnemyDied));
			Enemy.A_Damage = (Action<Enemy, DamageContainer>)Delegate.Remove(Enemy.A_Damage, new Action<Enemy, DamageContainer>(OnEnemyDamage));
			PlayerInventory.A_GoldChange = (Action<PlayerInventory, int>)Delegate.Remove(PlayerInventory.A_GoldChange, new Action<PlayerInventory, int>(OnGoldChange));
			ProgressionSaveFile.A_SilverChanged = (Action<int>)Delegate.Remove(ProgressionSaveFile.A_SilverChanged, new Action<int>(OnSilverChange));
			ChestWindowUi.A_Close = (Action)Delegate.Remove(ChestWindowUi.A_Close, new Action(OnChestOpened));
			ItemInventory.A_ItemAdded = (Action<EItem>)Delegate.Remove(ItemInventory.A_ItemAdded, new Action<EItem>(OnItemAdded));
			MyAchievements.A_Unlocked = (Action<MyAchievement>)Delegate.Remove(MyAchievements.A_Unlocked, new Action<MyAchievement>(OnAchievementUnlocked));
			ProgressionSaveFile.A_UnlockablePurchased = (Action<UnlockableBase>)Delegate.Remove(ProgressionSaveFile.A_UnlockablePurchased, new Action<UnlockableBase>(OnUnlockPurchased));
			WeaponAttack.A_SpawnedProjectileSuccessfully = (Action<ProjectileBase>)Delegate.Remove(WeaponAttack.A_SpawnedProjectileSuccessfully, new Action<ProjectileBase>(OnProjectileSpawned));
			DetectInteractables.A_Interacted = (Action<BaseInteractable, bool>)Delegate.Remove(DetectInteractables.A_Interacted, new Action<BaseInteractable, bool>(OnInteracted));
			ChargeShrine.A_Charged = (Action<bool>)Delegate.Remove(ChargeShrine.A_Charged, new Action<bool>(OnShrineCharged));
			InteractableShrineChallenge.A_Completed = (Action)Delegate.Remove(InteractableShrineChallenge.A_Completed, new Action(OnChallengeShrineCompleted));
			InteractableChest.A_ChestBought = (Action)Delegate.Remove(InteractableChest.A_ChestBought, new Action(OnChestBought));
			InteractableShadyGuy.A_ShadyGuyDone = (Action<InteractableShadyGuy>)Delegate.Remove(InteractableShadyGuy.A_ShadyGuyDone, new Action<InteractableShadyGuy>(OnShadyGuyUsed));
			ItemIceCube.A_FreezeEnemy = (Action)Delegate.Combine(ItemIceCube.A_FreezeEnemy, new Action(OnIcecubeFreezeEnemy));
			PlayerXp.A_XpAdded = (Action<PlayerXp, int>)Delegate.Remove(PlayerXp.A_XpAdded, new Action<PlayerXp, int>(OnXpAdded));
			PlayerHealth.A_TakeDamage = (Action<PlayerHealth, DamageContainer, bool>)Delegate.Remove(PlayerHealth.A_TakeDamage, new Action<PlayerHealth, DamageContainer, bool>(OnPlayerTakeDamage));
			PlayerHealth.A_Evaded = (Action<Enemy>)Delegate.Remove(PlayerHealth.A_Evaded, new Action<Enemy>(OnEvade));
			PlayerHealth.A_LifestealHealing = (Action<int>)Delegate.Remove(PlayerHealth.A_LifestealHealing, new Action<int>(OnLifestealHealing));
			PlayerHealth.A_Died = (Action)Delegate.Remove(PlayerHealth.A_Died, new Action(OnDead));
			Pickup.A_PickupTriggered = (Action<Pickup>)Delegate.Remove(Pickup.A_PickupTriggered, new Action<Pickup>(OnPickup));
			InteractableMicrowave.A_Exploded = (Action)Delegate.Remove(InteractableMicrowave.A_Exploded, new Action(OnMicrowaveExploded));
			ItemKevin.A_PunchedByKevin = (Action<int>)Delegate.Remove(ItemKevin.A_PunchedByKevin, new Action<int>(OnPunchedByKevin));
		}

		private static void AddValue(EMyStat stat, int value)
		{
			MyStats.AddValue(stat, value);
			RunStats.AddValue(stat, value);
		}

		private static void AddValue(string statKey, int value)
		{
			MyStats.AddValue(statKey, value);
			RunStats.AddValue(statKey, value);
		}

		private static void OnGoldChange(PlayerInventory inv, int amount)
		{
			if (amount > 0)
			{
				AddValue(EMyStat.goldEarned, amount);
			}
			else
			{
				AddValue(EMyStat.goldSpent, -amount);
			}
		}

		private static void OnSilverChange(int change)
		{
			if (change > 0)
			{
				AddValue(EMyStat.silverEarned, change);
			}
		}

		private static void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
		{
			AddValue(EMyStat.kills, 1);
			if (enemy.IsElite())
			{
				AddValue(EMyStat.eliteKills, 1);
			}
			if (enemy.IsBoss() && !enemy.IsStageBoss())
			{
				AddValue(EMyStat.minibossKills, 1);
				if (MyPlayer.Instance.inventory.characterData.eCharacter == ECharacter.Calcium)
				{
					AddValue(EMyStat.minibossKillsCalcium, 1);
				}
			}
			if (enemy.IsStageBoss())
			{
				AddValue(EMyStat.bossKills, 1);
				if (MapController.IsFinalBossStage())
				{
					AddValue(EMyStat.finalBossKills, 1);
				}
			}
			if (StatTrackingUtility.IsSkeleton(enemy))
			{
				AddValue(EMyStat.skeletonKills, 1);
			}
			if (StatTrackingUtility.IsGoblin(enemy))
			{
				AddValue(EMyStat.goblinKills, 1);
			}
			AddValue(StatTrackingUtility.GetKeyKillsEnemy(enemy), 1);
			if (deathSource != null && !string.IsNullOrEmpty(deathSource.damageSource))
			{
				AddValue(StatTrackingUtility.GetKeyKillsSource(deathSource), 1);
				if (deathSource.element == EElement.Fire)
				{
					AddValue(EMyStat.fireKills, 1);
				}
				else if (deathSource.element == EElement.Lightning)
				{
					AddValue(EMyStat.lightningKills, 1);
				}
				if (deathSource.damageSource == PlayerHealth.thornsDamageSource && enemy.enemyData.enemyName == EEnemy.CactusShooter)
				{
					AddValue(EMyStat.cactusKillsWithThorns, 1);
				}
				if (MyPlayer.Instance.inventory.characterData.eCharacter == ECharacter.Athena && deathSource.damageSource == ItemQuinsMask.damageSource)
				{
					AddValue(EMyStat.quinsMaskKillsAsAthena, 1);
				}
				if (MyPlayer.Instance.inventory.characterData.eCharacter == ECharacter.Birdo && deathSource.damageSource == minesWeaponDamageSource)
				{
					AddValue(EMyStat.birdoFlyingMinesKills, 1);
					MyLogger.LogError("Flying birdo mines kills: " + MyStats.GetStat(EMyStat.birdoFlyingMinesKills.ToString()));
				}
			}
			if (StatTrackingUtility.IsWisp(enemy) && MyPlayer.Instance.inventory.characterData.eCharacter == ECharacter.Fox)
			{
				AddValue(EMyStat.foxWispsKills, 1);
			}
			if (MyPlayer.Instance.playerMovement.GetAverageVelocity() < 0.1f)
			{
				AddValue(EMyStat.standingStillKills, 1);
			}
			if (MyPlayer.Instance.playerMovement.isTouchingTornado && deathSource.damageSource == tornadoDamageSource)
			{
				AddValue(EMyStat.killsInTornadoWithTornado, 1);
			}
			AddValue(StatTrackingUtility.GetKeyKillsCharacter(MyPlayer.Instance.character), 1);
		}

		private static void OnEnemyDamage(Enemy enemy, DamageContainer dc)
		{
			if (dc.crit)
			{
				AddValue(EMyStat.crits, 1);
			}
		}

		private static void OnChestOpened()
		{
			AddValue(EMyStat.chestsOpened, 1);
		}

		private static void OnItemAdded(EItem eItem)
		{
			AddValue(EMyStat.itemsPickedUp, 1);
		}

		private static void OnXpAdded(PlayerXp playerXp, int amount)
		{
			AddValue(EMyStat.xpGained, amount);
		}

		private static void OnAchievementUnlocked(MyAchievement ach)
		{
			RunStats.AddAchievement(ach);
			MyStats.SetValueForce(EMyStat.questsCompleted.ToString(), SaveManager.Instance.progression.achievements.Count);
			if (ach is ChallengeData)
			{
				MyAchievements.GetAchievementTypeProgress(EAchievementType.Challenges, out var completed, out var _, out var _);
				MyStats.SetValueForce(EMyStat.challengesCompleted.ToString(), completed);
			}
		}

		private static void OnUnlockPurchased(UnlockableBase unlock)
		{
			MyStats.SetValueForce(EMyStat.unlocksPurchased.ToString(), SaveManager.Instance.progression.purchases.Count);
		}

		private static void OnProjectileSpawned(ProjectileBase projectileBase)
		{
			AddValue(EMyStat.projectilesFired, 1);
		}

		private static void OnInteracted(BaseInteractable interactable, bool success)
		{
			if (interactable is InteractablePot && success)
			{
				AddValue(EMyStat.potsBroken, 1);
				A_PotBroken?.Invoke();
			}
			if (interactable is InteractableShrineMagnet && success)
			{
				AddValue(EMyStat.shrineSucc, 1);
			}
		}

		private static void OnShrineCharged(bool notInterrupted)
		{
			AddValue(EMyStat.shrineCharge, 1);
			if (MapController.currentMap.eMap == EMap.Desert && MapEventsDesert.IsActiveStorm() && MyTime.stageTimer >= MapEventsDesert.currentStormStartedAtTime + 2f)
			{
				AddValue(EMyStat.shrineChargeSandstorm, 1);
			}
		}

		private static void OnChallengeShrineCompleted()
		{
			AddValue(EMyStat.shrineChallenge, 1);
		}

		private static void OnChestBought()
		{
			AddValue(EMyStat.chestsBought, 1);
		}

		private static void OnShadyGuyUsed(InteractableShadyGuy shadyGuy)
		{
			switch (shadyGuy.rarity)
			{
			case EItemRarity.Common:
				AddValue(EMyStat.shadyGuysBlack, 1);
				break;
			case EItemRarity.Rare:
				AddValue(EMyStat.shadyGuysBlue, 1);
				break;
			case EItemRarity.Epic:
				AddValue(EMyStat.shadyGuysPink, 1);
				break;
			case EItemRarity.Legendary:
				AddValue(EMyStat.shadyGuysGold, 1);
				break;
			}
		}

		private static void OnPlayerTakeDamage(PlayerHealth ph, DamageContainer dc, bool brokeShield)
		{
			if (dc.damageBlockedByArmor > 0)
			{
				AddValue(EMyStat.damageReductionArmor, dc.damageBlockedByArmor);
			}
			if (MyPlayer.Instance.character == ECharacter.SirOofie && dc.damageBlockedByArmor > 0)
			{
				AddValue(EMyStat.damageReductionArmorAsKnight, dc.damageBlockedByArmor);
			}
		}

		private static void OnEvade(Enemy attacker)
		{
			AddValue(EMyStat.evades, 1);
		}

		private static void OnLifestealHealing(int amount)
		{
			AddValue(EMyStat.lifestealHealing, amount);
		}

		private static void OnDead()
		{
			AddValue(EMyStat.runs, 1);
		}

		private static void OnIcecubeFreezeEnemy()
		{
			AddValue(EMyStat.icecubeFreezes, 1);
		}

		private static void OnPickup(Pickup pickup)
		{
			if (!nonPowerupPickups.Contains(pickup.ePickup))
			{
				AddValue(EMyStat.powerupsUsed, 1);
			}
		}

		private static void OnMicrowaveExploded()
		{
			AddValue(EMyStat.microwavesExploded, 1);
		}

		private static void OnPunchedByKevin(int times)
		{
			AddValue(EMyStat.kevinPunches, times);
		}

		public static string GetStatString(EMyStat stat)
		{
			if (!statStrings.TryGetValue(stat, out var value))
			{
				value = stat.ToString();
				statStrings.Add(stat, value);
			}
			return value;
		}

		public static string GetCharacterRunsString(ECharacter character)
		{
			return "runsAs" + character;
		}

		static TrackStats()
		{
			minesWeaponDamageSource = EWeapon.Mine.ToString();
			tornadoDamageSource = EWeapon.Tornado.ToString();
			nonPowerupPickups = new HashSet<EPickup>
			{
				EPickup.Gold,
				EPickup.Silver,
				EPickup.Xp
			};
			statStrings = new Dictionary<EMyStat, string>();
		}
	}
}
