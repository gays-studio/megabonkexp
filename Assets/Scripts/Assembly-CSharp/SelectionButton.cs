using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public abstract class SelectionButton : MonoBehaviour, ISelectHandler, IEventSystemHandler, IDeselectHandler
{
	public GameObject selectionOverlay;

	public RawImage i_icon;

	public TextMeshProUGUI t_name;

	private Button button;

	protected bool clicked;

	protected bool selected;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23973E9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23974A7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected abstract void Init();

	protected abstract void Cleanup();

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2397522) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Enable()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2397944) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void Disable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23979AB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected void OnClick()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23979F4) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	protected abstract void OnClicked();

	protected void UpdateSelectionOverlay()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2395E45) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void OnSelect(BaseEventData eventData)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2397A34) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void SelectCharacter()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2397A74) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	protected abstract void OnSelectedCharacter();

	public void OnDeselect(BaseEventData eventData)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2397AB1) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
