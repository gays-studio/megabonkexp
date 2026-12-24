using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Saves___Serialization.Progression.Achievements
{
	public abstract class UnlockableBase : ScriptableObject, IComparable<UnlockableBase>
	{
		public bool isEnabled;

		public bool showInUnlocks;

		public bool canAlwaysToggle;

		public string author;

		public int price;

		public int sortingPriority;

		public LocalizedString localizedName;

		public LocalizedString localizedDescription;

		public List<LocalizationKey> serializedLocalizationKeys;

		public List<LocalizationKey> serializedLocalizationKeysName;

		public virtual string GetName()
		{
			if (localizedName.IsEmpty)
			{
				return "";
			}
			if (GetKeysName() != null && GetKeysName().Count > 0)
			{
				return localizedName.GetLocalizedString(GetKeysName());
			}
			return localizedName.GetLocalizedString();
		}

		public virtual string GetDescription()
		{
			if (localizedDescription.IsEmpty)
			{
				return "";
			}
			if (GetKeysDesc() != null && GetKeysDesc().Count > 0)
			{
				return localizedDescription.GetLocalizedString(GetKeysDesc());
			}
			return localizedDescription.GetLocalizedString();
		}

		private Dictionary<string, string> GetKeysDesc()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (LocalizationKey serializedLocalizationKey in serializedLocalizationKeys)
			{
				dictionary.Add(serializedLocalizationKey.key, serializedLocalizationKey.localizedValue.GetLocalizedString());
			}
			return dictionary;
		}

		private Dictionary<string, string> GetKeysName()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (LocalizationKey item in serializedLocalizationKeysName)
			{
				dictionary.Add(item.key, item.localizedValue.GetLocalizedString());
			}
			return dictionary;
		}

		public virtual int GetPrice()
		{
			return Mathf.RoundToInt((float)price * 1.75f);
		}

		public abstract Texture GetIcon();

		public abstract MyAchievement GetUnlockRequirement();

		public abstract UnlockableBase GetUnlockableRequirement();

		public abstract string GetUnlockableTypeDisplayString();

		public abstract string GetInternalName();

		public bool CanBuy()
		{
			return SaveManager.Instance.progression.silver >= GetPrice();
		}

		public virtual int CompareTo(UnlockableBase other)
		{
			int num = GetPrice().CompareTo(other.GetPrice());
			if (num == 0)
			{
				return sortingPriority.CompareTo(other.sortingPriority);
			}
			return num;
		}

		protected UnlockableBase()
		{
			isEnabled = true;
			showInUnlocks = true;
		}
	}
}
