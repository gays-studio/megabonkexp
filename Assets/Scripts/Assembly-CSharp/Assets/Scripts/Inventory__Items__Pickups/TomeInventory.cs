using System;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Tomes;

namespace Assets.Scripts.Inventory__Items__Pickups
{
	public class TomeInventory
	{
		private bool isMaxed;

		public static Action<ETome, EStat> A_TomeUpgrade;

		public Dictionary<ETome, int> tomeLevels;

		public Dictionary<EStat, HashSet<ETome>> statToTomes;

		public Dictionary<ETome, StatModifier> tomeUpgrade;

		public void AddTome(TomeData tomeData, List<StatModifier> upgradeOffer, ERarity rarity)
		{
			if (!tomeLevels.ContainsKey(tomeData.eTome))
			{
				tomeLevels.Add(tomeData.eTome, 0);
			}
			if (tomeLevels[tomeData.eTome] >= tomeData.GetMaxLevel())
			{
				MyLogger.LogError("Tried to upgrade tome: " + tomeData.eTome + " but it's already maxed!");
			}
			else
			{
				tomeLevels[tomeData.eTome]++;
			}
			if (!statToTomes.ContainsKey(tomeData.statModifier.stat))
			{
				statToTomes.Add(tomeData.statModifier.stat, new HashSet<ETome>());
			}
			if (!tomeUpgrade.ContainsKey(tomeData.eTome))
			{
				StatModifier statModifier = new StatModifier
				{
					stat = tomeData.statModifier.stat,
					modifyType = tomeData.statModifier.modifyType
				};
				if (tomeData.statModifier.modifyType == EStatModifyType.Multiplication)
				{
					statModifier.modification = 1f;
				}
				else
				{
					statModifier.modification = 0f;
				}
				tomeUpgrade.Add(tomeData.eTome, statModifier);
			}
			foreach (StatModifier item in upgradeOffer)
			{
				tomeUpgrade[tomeData.eTome].modification += item.modification;
			}
			statToTomes[tomeData.statModifier.stat].Add(tomeData.eTome);
			CheckMaxed();
			TomeUtility.CheckSpecialTomes(tomeData, rarity);
			A_TomeUpgrade?.Invoke(tomeData.eTome, tomeData.statModifier.stat);
		}

		public void AddMaxedTome(TomeData tomeData)
		{
			tomeLevels[tomeData.eTome] = tomeData.GetMaxLevel();
			if (!statToTomes.ContainsKey(tomeData.statModifier.stat))
			{
				statToTomes.Add(tomeData.statModifier.stat, new HashSet<ETome>());
			}
			statToTomes[tomeData.statModifier.stat].Add(tomeData.eTome);
			A_TomeUpgrade?.Invoke(tomeData.eTome, tomeData.statModifier.stat);
		}

		public int GetTomeLevel(ETome tome)
		{
			if (tomeLevels.ContainsKey(tome))
			{
				return tomeLevels[tome];
			}
			return 0;
		}

		public int GetNumTomes()
		{
			return tomeLevels.Count;
		}

		private void CheckMaxed()
		{
			foreach (KeyValuePair<ETome, int> tomeLevel in tomeLevels)
			{
				if (!IsMaxLevel(tomeLevel.Key))
				{
					isMaxed = false;
					return;
				}
			}
			isMaxed = true;
		}

		private bool IsMaxLevel(ETome eTome)
		{
			if (!tomeLevels.ContainsKey(eTome))
			{
				return false;
			}
			return tomeLevels[eTome] >= DataManager.Instance.GetTome(eTome).GetMaxLevel();
		}

		public bool IsMaxed()
		{
			if (GetNumTomes() < InventoryUtility.GetNumAvailableTomeSlots())
			{
				return false;
			}
			foreach (KeyValuePair<ETome, int> tomeLevel in tomeLevels)
			{
				if (!IsMaxLevel(tomeLevel.Key))
				{
					return false;
				}
			}
			return true;
		}

		public bool HasTome(ETome eTome)
		{
			return tomeLevels.ContainsKey(eTome);
		}

		public TomeInventory()
		{
			tomeLevels = new Dictionary<ETome, int>();
			statToTomes = new Dictionary<EStat, HashSet<ETome>>();
			tomeUpgrade = new Dictionary<ETome, StatModifier>();
		}
	}
}
