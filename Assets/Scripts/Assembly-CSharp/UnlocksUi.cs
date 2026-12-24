using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;
using UnityEngine;

public class UnlocksUi : MonoBehaviour
{
	private List<UnlockContainer> unlockContainers;

	public GameObject unlockContainerPrefab;

	public Transform contentParent;

	public ButtonNavigationSelectionOnly tabButtons;

	public TabGridNavigation tabGridNavigation;

	public GameObject exclChar;

	public GameObject exclWeapon;

	public GameObject exclTome;

	public GameObject exclItem;

	public GameObject exclHats;

	public GameObject[] exclamationMarks;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21ABA7D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21ABCB1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnEnable()
	{
		UpdateExclamationMarks();
	}

	public void FocusCharacterPurchase(CharacterData character)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21AC5E9) is corrupt (Mismatched instance parameter. Expecting an instance of ButtonNavigationSelectionOnly, actually {'this' (function parameter, type UnlocksUi)}) and cannot be created as IL.");
	}

	private void UpdateExclamationMarks()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21ABF80) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnTabSelected(int index)
	{
		throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x21AC7CF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Refresh(List<UnlockableBase> unlockables)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21AC9A7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public UnlocksUi()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21ACE29) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
