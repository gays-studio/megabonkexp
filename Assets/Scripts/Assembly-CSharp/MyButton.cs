using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public abstract class MyButton : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
	public enum EButtonState
	{
		Active = 0,
		Inactive = 1,
		InactiveWithSelection = 2
	}

	protected bool isHovering;

	public Transform scaleOnHover;

	protected Button button;

	public float hoverScale;

	private EButtonState state;

	public GameObject disabledOverlay;

	public AudioClip customSfx;

	protected float selectedAtTime;

	protected void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238EB96) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetFocus(bool focus)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238ECE8) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetInteractable(bool interactable)
	{
		RefreshState();
	}

	public void SetInteractableButKeepSelectionOn(bool interactable)
	{
		throw new AnalysisFailedException("An action of type AddRegToRegAction at (0x238EEC8) is corrupt (Missing an argument) and cannot be created as IL.");
	}

	private void RefreshState()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238ED69) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetDisabledOverlayButKeepInteractable(bool enabled)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238EF29) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public abstract void StartHover();

	public abstract void StopHover();

	protected abstract void OnClick();

	protected void PlaySfx()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238EFB2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void OnSelect(BaseEventData eventData)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238F02E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238F0CB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public Button GetButton()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238ECA7) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected MyButton()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2383A90) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
