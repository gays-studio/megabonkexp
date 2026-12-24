using System;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class UnlocksFooter : MonoBehaviour
{
	public TextMeshProUGUI t_unlockName;

	public TextMeshProUGUI t_unlockDescription;

	public UnlockContainer unlockContainer;

	public MyButton buyButton;

	public RequirementPrefab[] reqContainers;

	public RequirementsContainer requirementsContainer;

	public GameObject buyContainer;

	public TextMeshProUGUI t_buyPrice;

	public TextMeshProUGUI t_suggestedBy;

	public UnlocksExtraInformation extraInformation;

	public ButtonNavigationSelectionOnly tabNavigation;

	public static Action<UnlockableBase> A_Purchased;

	private UnlockContainer lastSelected;

	private Vector2 reqContainerPosDefault;

	private Vector2 reqContainerPosSmall;

	private Vector2 reqContainerScaleDefault;

	private Vector2 reqContainerScaleSmall;

	public Window parentWindow;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x21AA5F5) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21AA9C2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnTabChanged(int index)
	{
		SetEmpty();
	}

	private void SetEmpty()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21AA8A2) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnUnlockSelected(UnlockContainer container)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21AAC0D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Refresh(UnlockContainer container)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21AAD30) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnUnlockClicked(UnlockContainer container)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21AB39B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void TryBuyUnlockable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21AB4D5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
