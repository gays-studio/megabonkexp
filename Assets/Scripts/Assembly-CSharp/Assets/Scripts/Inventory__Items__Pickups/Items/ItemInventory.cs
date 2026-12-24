using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{
	public class ItemInventory
	{
		public Dictionary<EItem, ItemBase> items;

		public static Action<EStat> A_StatsChanged;

		public static Action<EItem> A_ItemAdded;

		public static Action<EItem, bool> A_ItemRemoved;

		private HashSet<EItem> itemsWithOnHitProcs;

		private HashSet<EItem> itemsWithPreAttackProcs;

		private List<EItem> itemsWithOnHitSorted;

		private List<EItem> itemsSorted;

		private Dictionary<EItem, string> itemToStringCache;

		private DamageContainer postDamageDc;

		public ItemInventory()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x227FCC6) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void AddItem(EItem eItem)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x227FF78) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public void AddItem(EItem eItem, int count)
		{
			if (eItem > EItem.Key)
			{
				AddItem(eItem);
				while (eItem != EItem.Key)
				{
				}
			}
		}

		public ItemBase GetItem(EItem eItem)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2280445) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void RemoveItem(EItem eItem, bool showEffect = true)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x228051B) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private void SortItems()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22802FA) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void SortOnHitItems()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x228038A) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2280897) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public StatComponents PreAttack(DamageContainer dc, StatComponents itemModifierStatComponents)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2280A7C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void PostDamage(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2280C5C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnLateFixedUpdate()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2280F86) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void StatWasModified(EStat stat)
		{
		}

		public int GetAmount(EItem eItem)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2274195) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public int GetUniqueItemsInRarity(EItemRarity itemRarity)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2281150) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x228134B) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
