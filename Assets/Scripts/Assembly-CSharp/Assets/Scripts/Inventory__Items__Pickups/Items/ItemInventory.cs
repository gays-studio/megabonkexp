using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using UnityEngine;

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
			items = new Dictionary<EItem, ItemBase>();
			itemsWithOnHitProcs = new HashSet<EItem>();
			itemsWithPreAttackProcs = new HashSet<EItem>();
			itemsWithOnHitSorted = new List<EItem>();
			itemsSorted = new List<EItem>();
			itemToStringCache = new Dictionary<EItem, string>();
			postDamageDc = new DamageContainer(0f, "");
			LateFixedUpdate.A_LateUpdate += OnLateFixedUpdate;
		}

		public void AddItem(EItem eItem)
		{
			if (ChallengesTracker.HasChallengeModifier("no_items") && eItem != EItem.CryptKey && eItem != EItem.CageKey)
			{
				return;
			}
			if (!items.ContainsKey(eItem))
			{
				ItemBase itemBase = ItemFactory.CreateItem(eItem, this);
				itemBase.Init();
				items.Add(eItem, itemBase);
			}
			items[eItem].AddAmount();
			if (!itemsSorted.Contains(eItem))
			{
				itemsSorted.Add(eItem);
				SortItems();
			}
			if (items[eItem].HasOnHitEffectProc() && !itemsWithOnHitProcs.Contains(eItem))
			{
				itemsWithOnHitProcs.Add(eItem);
				if (!itemsWithOnHitSorted.Contains(eItem))
				{
					itemsWithOnHitSorted.Add(eItem);
					SortOnHitItems();
				}
			}
			if (items[eItem].HasPreAttackProc() && !itemsWithPreAttackProcs.Contains(eItem))
			{
				itemsWithPreAttackProcs.Add(eItem);
			}
			A_ItemAdded?.Invoke(eItem);
		}

		public void AddItem(EItem eItem, int count)
		{
			for (int i = 0; i < count; i++)
			{
				AddItem(eItem);
			}
		}

		public ItemBase GetItem(EItem eItem)
		{
			if (!items.ContainsKey(eItem))
			{
				return null;
			}
			return items[eItem];
		}

		public void RemoveItem(EItem eItem, bool showEffect = true)
		{
			if (!items.ContainsKey(eItem))
			{
				return;
			}
			items[eItem].RemoveAmount();
			if (items[eItem].amount <= 0)
			{
				if (items[eItem].HasOnHitEffectProc() && itemsWithOnHitProcs.Contains(eItem))
				{
					itemsWithOnHitProcs.Remove(eItem);
					if (itemsWithOnHitSorted.Contains(eItem))
					{
						itemsWithOnHitSorted.Remove(eItem);
						SortOnHitItems();
					}
				}
				if (items[eItem].HasPreAttackProc() && itemsWithPreAttackProcs.Contains(eItem))
				{
					itemsWithPreAttackProcs.Remove(eItem);
				}
				items[eItem].Cleanup();
				items.Remove(eItem);
				if (itemsSorted.Contains(eItem))
				{
					itemsSorted.Remove(eItem);
					SortItems();
				}
			}
			A_ItemRemoved?.Invoke(eItem, showEffect);
		}

		private void SortItems()
		{
			itemsSorted.Sort(delegate(EItem a, EItem b)
			{
				ItemData item = DataManager.Instance.GetItem(a);
				ItemData item2 = DataManager.Instance.GetItem(b);
				if ((UnityEngine.Object)item != (UnityEngine.Object)null && (UnityEngine.Object)item2 != (UnityEngine.Object)null)
				{
					int num = item.itemTickPriority.CompareTo(item2.itemTickPriority);
					if (num != 0)
					{
						return num;
					}
				}
				if (!itemToStringCache.ContainsKey(a))
				{
					itemToStringCache[a] = a.ToString();
				}
				if (!itemToStringCache.ContainsKey(b))
				{
					itemToStringCache[b] = b.ToString();
				}
				return string.Compare(itemToStringCache[a], itemToStringCache[b], StringComparison.Ordinal);
			});
		}

		private void SortOnHitItems()
		{
			itemsWithOnHitSorted.Sort(delegate(EItem a, EItem b)
			{
				if (!itemToStringCache.ContainsKey(a))
				{
					itemToStringCache[a] = a.ToString();
				}
				if (!itemToStringCache.ContainsKey(b))
				{
					itemToStringCache[b] = b.ToString();
				}
				return string.Compare(itemToStringCache[a], itemToStringCache[b], StringComparison.Ordinal);
			});
		}

		public void Tick()
		{
			if (MyTime.paused)
			{
				return;
			}
			foreach (EItem item in itemsSorted)
			{
				items[item].Tick();
			}
		}

		public StatComponents PreAttack(DamageContainer dc, StatComponents itemModifierStatComponents)
		{
			itemModifierStatComponents.Recycle();
			foreach (EItem itemsWithPreAttackProc in itemsWithPreAttackProcs)
			{
				items[itemsWithPreAttackProc].PreAttack(dc, itemModifierStatComponents);
			}
			return itemModifierStatComponents;
		}

		public void PostDamage(DamageContainer dc)
		{
			if (dc.procCoefficient <= 0f)
			{
				return;
			}
			postDamageDc.Copy(dc);
			int num = 1;
			if (items.ContainsKey(EItem.OverpoweredLamp))
			{
				num += items[EItem.OverpoweredLamp].amount;
			}
			for (int i = 0; i < num; i++)
			{
				foreach (EItem item in itemsWithOnHitSorted)
				{
					ItemBase itemBase = items[item];
					if ((UnityEngine.Object)dc.enemy == (UnityEngine.Object)null)
					{
						return;
					}
					itemBase.ProcOnHitEffects(postDamageDc);
				}
			}
		}

		private void OnLateFixedUpdate()
		{
			if (MyTime.paused)
			{
				return;
			}
			foreach (KeyValuePair<EItem, ItemBase> item in items)
			{
				item.Value.LateFixedUpdate();
			}
		}

		public void StatWasModified(EStat stat)
		{
			A_StatsChanged?.Invoke(stat);
		}

		public int GetAmount(EItem eItem)
		{
			if (!items.ContainsKey(eItem))
			{
				return 0;
			}
			return items[eItem].amount;
		}

		public int GetUniqueItemsInRarity(EItemRarity itemRarity)
		{
			int num = 0;
			foreach (EItem key in items.Keys)
			{
				if (DataManager.Instance.GetItem(key).rarity == itemRarity)
				{
					num++;
				}
			}
			return num;
		}

		public void Cleanup()
		{
			LateFixedUpdate.A_LateUpdate -= OnLateFixedUpdate;
			foreach (ItemBase value in items.Values)
			{
				value.Cleanup();
			}
			itemsWithOnHitProcs.Clear();
		}
	}
}
