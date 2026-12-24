using System;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UnlockContainer : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
	public UnlockableBase unlockable;

	public RawImage icon;

	public RawImage fullReleaseOnly;

	public RawImage backgroundLocked;

	public RawImage backgroundUnlocked;

	public Texture t_unknown;

	public string requirementsString;

	public bool isUnlocked;

	public bool fullGameOnly;

	public bool isPurchased;

	public GameObject notPurchasedOverlay;

	public TextMeshProUGUI t_price;

	public GameObject alert;

	public GameObject activationToggle;

	public GameObject activationToggleCheckmark;

	public GameObject unactivatedOverlay;

	private Button button;

	public static Action<UnlockContainer> A_Selected;

	public static Action<UnlockContainer> A_Clicked;

	public Color defaultBackgroundColor;

	public bool visualsOnlyNoButton;

	public static Action A_RemovedAlert;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A7A4B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21A7B92) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnEnable()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A7C86) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void Set(UnlockableBase unlockable)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A7D82) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetEmpty()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A859B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetUnlocked(bool isUnlocked)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A84FD) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetAchievement(MyAchievement ach)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A8624) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private Color GetBackgroundColor(UnlockableBase unlockable)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A8461) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void OnSelect(BaseEventData eventData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21A875B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void ToggleActivation()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A8B06) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnPurchased(UnlockableBase unlockable)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21A8D4B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
