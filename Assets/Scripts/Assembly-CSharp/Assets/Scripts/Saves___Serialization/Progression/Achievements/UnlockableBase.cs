using System;
using System.Collections.Generic;
using Cpp2IlInjected;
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
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2248CAB) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Localization.LocalizedReference, actually {'this' (function parameter, type Assets.Scripts.Saves___Serialization.Progression.Achievements.UnlockableBase)}) and cannot be created as IL.");
		}

		public virtual string GetDescription()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x224901B) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Localization.LocalizedReference, actually {'this' (function parameter, type Assets.Scripts.Saves___Serialization.Progression.Achievements.UnlockableBase)}) and cannot be created as IL.");
		}

		private Dictionary<string, string> GetKeysDesc()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x224918E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private Dictionary<string, string> GetKeysName()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2248E1E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public virtual int GetPrice()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x2249371) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
		}

		public abstract Texture GetIcon();

		public abstract MyAchievement GetUnlockRequirement();

		public abstract UnlockableBase GetUnlockableRequirement();

		public abstract string GetUnlockableTypeDisplayString();

		public abstract string GetInternalName();

		public bool CanBuy()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222B411) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public virtual int CompareTo(UnlockableBase other)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2249471) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected UnlockableBase()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22494C0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
