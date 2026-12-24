using Assets.Scripts.Managers;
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

	public float hoverScale = 1.05f;

	private EButtonState state;

	public GameObject disabledOverlay;

	public AudioClip customSfx;

	protected float selectedAtTime;

	protected void Awake()
	{
		GetButton().onClick.AddListener(OnClick);
		GetButton().onClick.AddListener(PlaySfx);
	}

	public void SetFocus(bool focus)
	{
		GetButton().enabled = focus;
		GetButton().interactable = focus;
		if (focus)
		{
			RefreshState();
		}
	}

	public void SetInteractable(bool interactable)
	{
		state = ((!interactable) ? EButtonState.Inactive : EButtonState.Active);
		RefreshState();
	}

	public void SetInteractableButKeepSelectionOn(bool interactable)
	{
		state = ((!interactable) ? EButtonState.InactiveWithSelection : EButtonState.Active);
		RefreshState();
	}

	private void RefreshState()
	{
		switch (state)
		{
		case EButtonState.Active:
			GetButton().enabled = true;
			GetButton().interactable = true;
			if (disabledOverlay != null)
			{
				disabledOverlay.SetActive(value: false);
			}
			break;
		case EButtonState.Inactive:
			GetButton().enabled = false;
			GetButton().interactable = false;
			if (disabledOverlay != null)
			{
				disabledOverlay.SetActive(value: true);
			}
			break;
		case EButtonState.InactiveWithSelection:
			GetButton().enabled = true;
			GetButton().interactable = false;
			if (disabledOverlay != null)
			{
				disabledOverlay.SetActive(value: true);
			}
			break;
		}
	}

	public void SetDisabledOverlayButKeepInteractable(bool enabled)
	{
		if (disabledOverlay != null)
		{
			disabledOverlay.SetActive(enabled);
		}
	}

	public abstract void StartHover();

	public abstract void StopHover();

	protected abstract void OnClick();

	protected void PlaySfx()
	{
		if (customSfx != null)
		{
			AudioManager.Instance.PlaySfx(customSfx);
		}
		else
		{
			AudioManager.Instance.PlayButtonEnter();
		}
	}

	public void OnSelect(BaseEventData eventData)
	{
		selectedAtTime = Time.time;
		ButtonManager.StartedHoveringButton(this);
		AudioManager.Instance?.PlayButtonSelect();
	}

	protected void Update()
	{
		if (!(scaleOnHover == null))
		{
			if (isHovering)
			{
				scaleOnHover.localScale = Vector3.Lerp(scaleOnHover.localScale, Vector3.one * hoverScale, Time.deltaTime * 18f);
			}
			else
			{
				scaleOnHover.localScale = Vector3.Lerp(scaleOnHover.localScale, Vector3.one, Time.deltaTime * 18f);
			}
		}
	}

	public Button GetButton()
	{
		if (button == null)
		{
			button = GetComponent<Button>();
		}
		return button;
	}
}
