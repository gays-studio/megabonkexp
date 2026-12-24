using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts._Data.Progression;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Saves___Serialization.Progression.Achievements
{
	[CreateAssetMenu(menuName = "Me/Progression/Unlock", order = 1)]
	public class MyAchievement : ScriptableObject, IComparable<MyAchievement>
	{
		public LocalizedString localizedName;

		public LocalizedString localizedDescription;

		public bool isEnabled;

		public bool isHidden;

		[HideInInspector]
		public string internalName;

		public string statName;

		public int targetValue;

		public float targetValueFloat;

		public string targetValueString;

		public Texture icon;

		public int sortingOrder;

		public EAchievementDifficulty difficulty;

		public EAchievementType achievementType;

		public List<LocalizationKey> serializedLocalizationKeys;

		public int achIteration;

		public bool useIterations;

		public UnlockableBase unlockable
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2247E94) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2247EA4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public string GetUnlockDescription()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2247EFB) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Localization.LocalizedReference, actually {'this' (function parameter, type Assets.Scripts.Saves___Serialization.Progression.Achievements.MyAchievement)}) and cannot be created as IL.");
		}

		public virtual string GetDisplayName()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2248312) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Localization.LocalizedReference, actually {'this' (function parameter, type Assets.Scripts.Saves___Serialization.Progression.Achievements.MyAchievement)}) and cannot be created as IL.");
		}

		private Dictionary<string, string> GetKeys()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2248086) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public Texture GetIcon()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2248406) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public bool IsUsingTargetValue()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x223EA37) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool IsTrackingStat()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x223DDE7) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public virtual string GetUnlockRequirement()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2248450) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public string GetUnlockedString()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22484CB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public string GetRewardString()
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x224858F) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		public void SetUnlockable(UnlockableBase unlockable)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2248614) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		public bool IsCompleted()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x224863E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool IsClaimed()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22486A1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public float GetProgress()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22487C9) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public int GetCurrentValue()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22488DA) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public bool IsHiddenInMenus()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223FE45) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnValidate()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2248A76) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public bool IsVisible()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22404F4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool IsUnlocked()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2248AAE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public int GetSilverReward()
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x222BD83) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		public virtual int CompareTo(MyAchievement other)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2248B25) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
