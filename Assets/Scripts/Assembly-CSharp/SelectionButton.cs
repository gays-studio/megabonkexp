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
		button = GetComponent<Button>();
		button.onClick.AddListener(OnClick);
		Init();
	}

	private void OnDestroy()
	{
		button.onClick.RemoveListener(OnClick);
		Cleanup();
	}

	protected abstract void Init();

	protected abstract void Cleanup();

	private void Update()
	{
		if (selected || clicked)
		{
			i_icon.transform.localScale = Vector3.Lerp(i_icon.transform.localScale, Vector3.one * 1.1f, Time.deltaTime * 6f);
			t_name.transform.localScale = Vector3.Lerp(t_name.transform.localScale, Vector3.one * 1.1f, Time.deltaTime * 10f);
		}
		else
		{
			i_icon.transform.localScale = Vector3.Lerp(i_icon.transform.localScale, Vector3.one * 0.9f, Time.deltaTime * 6f);
			t_name.transform.localScale = Vector3.Lerp(t_name.transform.localScale, Vector3.one, Time.deltaTime * 10f);
		}
	}

	public void Enable()
	{
		clicked = false;
		button.interactable = true;
		UpdateSelectionOverlay();
	}

	public void Disable()
	{
		button.interactable = false;
		UpdateSelectionOverlay();
	}

	protected void OnClick()
	{
		clicked = true;
		UpdateSelectionOverlay();
		OnClicked();
	}

	protected abstract void OnClicked();

	protected void UpdateSelectionOverlay()
	{
		if (selected || clicked)
		{
			selectionOverlay.SetActive(true);
		}
		else
		{
			selectionOverlay.SetActive(false);
		}
	}

	public void OnSelect(BaseEventData eventData)
	{
		SelectCharacter();
	}

	public void SelectCharacter()
	{
		selected = true;
		UpdateSelectionOverlay();
		OnSelectedCharacter();
	}

	protected abstract void OnSelectedCharacter();

	public void OnDeselect(BaseEventData eventData)
	{
		selected = false;
		UpdateSelectionOverlay();
	}
}
