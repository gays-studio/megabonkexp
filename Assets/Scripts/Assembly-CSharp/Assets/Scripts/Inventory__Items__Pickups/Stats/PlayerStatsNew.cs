using System;
using System.Collections.Generic;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts._Data.ShopItems;
using Assets.Scripts._Data.Tomes;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
	public class PlayerStatsNew
	{
		public Dictionary<EStat, float> stats;

		public Dictionary<EStat, float> rawStats;

		public Dictionary<EStat, StatComponents> statValuesMap;

		private PlayerInventory playerInventory;

		public static Action<EStat> A_StatUpdate;

		private HashSet<EStat> queuedUpdateStats;

		private Dictionary<EStat, HashSet<EShopItem>> statToShopItems;

		private bool ignoreShopItems;

		private readonly List<EStat> statsToUpdateBuffer;

		public PlayerStatsNew(PlayerInventory inventory, bool ignoreShopItems = false)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22744B4) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2276D6A) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void Tick()
		{
			TryPopStatUpdatesQueue();
		}

		private void TryPopStatUpdatesQueue()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2277193) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void ForceUpdateStats()
		{
			TryPopStatUpdatesQueue();
		}

		private void QueueUpdateStatTome(ETome eTome, EStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x227731F) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private void QueueUpdateStat(EStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x227736F) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private void UpdateStat(EStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22754AA) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private void ApplyStatModifier(StatModifier modifier, int amount, ref float flatValues, ref float additionValues, ref float multiplicationValues)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2277384) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private float CheckFinalValue(EStat stat, float value)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2277593) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float GetBaseValue(EStat stat)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x22751D3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public float GetStat(EStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22776BE) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public float GetRawStat(EStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x227779F) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public float GetUnclampedStat(EStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22777EF) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}
	}
}
