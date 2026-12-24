using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts._Data.Tomes;
using Cpp2IlInjected;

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
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x223078F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2233EA3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static void OnFinalSwarmStart()
		{
		}

		private static void OnRunStarted()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x224088F) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private static void OnStageStarted()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2240933) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private static void OnPLayerInventoryInited(PlayerInventory inv)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2240B27) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnStatUpdate(EStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2240BE0) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private static void OnTick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2240EB3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private static void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x224144B) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private static void OnStageBossDefeated(bool isOpeningPortal)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2241E05) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnStageBossDefeatedInTime(float time)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x224359C) is corrupt (Found null operand in Arguments: []) and cannot be created as IL.");
		}

		private static void OnStageBossDefeatedNum(int numBosses)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22438AD) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private static void OnDamageTaken(PlayerHealth ph, DamageContainer dc, bool brokeShield)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2243B0F) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private static void OnEnemyDamaged(Enemy arg1, DamageContainer arg2)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2243B3B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnLevelUp(int level)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2243C09) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private static void OnChestBought()
		{
		}

		private static void OnShrineCharged(bool noChargeInterruption)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2243F38) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnChargeShrineSpawned()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22441EB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnMicrowaveUsed(EItem eItem)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22442AE) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private static void OnGhostBossDied()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2244537) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private static void OnWeaponAddedOrUpgraded(WeaponBase weapon)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2244749) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private static void OnTomeAddedOrUpgraded(ETome eTome, EStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2244C8E) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private static void OnItemAdded(EItem item)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2245920) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private static void OnPickupTriggered(Pickup pickup)
		{
		}

		private static void OnPotBroken()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2245CB9) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private static void OnInteracted(BaseInteractable interactable, bool success)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2245E2C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnCryptSpeedrun(float cryptTime)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2246438) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnInteractableUsedDebug(string debugName)
		{
			CheckPotUnlock(debugName);
			CheckPumpkinUnlock(debugName);
		}

		private static void OnMainMenuOpened()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2246BCB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void CheckPotUnlock(string debugName)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22467DB) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private static void CheckPumpkinUnlock(string debugName)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2246A31) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnUnlock(MyAchievement achUnlocked)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2247225) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private static void OnPurchased(UnlockableBase unlockable)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2247491) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public static void CheckCrownAchievement()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2246C91) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private static void OnLateFixedUpdate()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2247703) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		static AchievementTracker()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2247CEA) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
