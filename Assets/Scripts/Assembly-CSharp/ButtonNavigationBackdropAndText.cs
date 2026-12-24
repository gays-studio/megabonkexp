using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonNavigationBackdropAndText : MonoBehaviour, IButton, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	public MaskableGraphic overlay;

	public MaskableGraphic overlay_disabled;

	public MaskableGraphic text;

	public GameObject associatedContent;

	public bool isTabSelectable;

	[Range(0.5f, 2f)]
	public float overlayMultiplier;

	private Vector3 desiredScale;

	private Color textDefaultColor;

	private Color textSelectedColor;

	private Color c_overlayDefault;

	private Color c_overlayHover;

	private Color c_overlaySelected;

	private bool selected;

	private Button button;

	public void Select()
	{
		if (associatedContent != null)
		{
			associatedContent.SetActive(true);
		}
		if (isTabSelectable)
		{
			selected = true;
			text.color = textSelectedColor * overlayMultiplier;
			overlay.color = c_overlaySelected;
		}
	}

	public void Deselect(IButton newButton)
	{
		if (associatedContent != null && newButton.GetAssociatedContent() != null)
		{
			associatedContent.SetActive(false);
		}
		selected = false;
		text.color = textDefaultColor;
		overlay.color = c_overlayDefault;
	}

	public Button GetButton()
	{
		if (button == null)
		{
			button = GetComponent<Button>();
		}
		return button;
	}

	public GameObject GetAssociatedContent()
	{
		return associatedContent;
	}

	public bool IsTabSelectable()
	{
		return isTabSelectable;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!selected)
		{
			overlay.color = c_overlayHover * overlayMultiplier;
			desiredScale = Vector3.one * 1.05f;
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (!selected)
		{
			overlay.color = c_overlayDefault;
			desiredScale = Vector3.one;
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
	}

	private void Update()
	{
		transform.localScale = Vector3.Lerp(transform.localScale, desiredScale, Time.deltaTime * 18f);
	}

	public void Enable()
	{
		GetButton().interactable = true;
		if ((bool)overlay_disabled)
		{
			overlay_disabled.enabled = false;
		}
	}

	public void Disable()
	{
		GetButton().interactable = false;
		if ((bool)overlay_disabled)
		{
			overlay_disabled.enabled = true;
		}
	}

	public bool IsEnabled()
	{
		return GetButton().interactable;
	}

	public ButtonNavigationBackdropAndText()
	{
		isTabSelectable = true;
		overlayMultiplier = 1f;
		desiredScale = Vector3.one;
		textDefaultColor = Color.white;
		textSelectedColor = Color.cyan;
		c_overlayDefault = new Color(0f, 0f, 0f, 0f);
		c_overlayHover = new Color(0f, 0f, 0f, 0.25f);
		c_overlaySelected = new Color(0f, 0f, 0f, 0.6f);
	}
}
