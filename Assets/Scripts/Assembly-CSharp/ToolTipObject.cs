using UnityEngine;
using UnityEngine.EventSystems;

public class ToolTipObject : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[TextArea]
	public string text;

	private float hoverTimeForShow = 0.25f;

	private float startedHoveringTime;

	private bool hovering;

	private bool showed;

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!string.IsNullOrWhiteSpace(text) && !hovering)
		{
			hovering = true;
			showed = false;
			startedHoveringTime = Time.time;
		}
	}

	private void Update()
	{
		if (hovering && !showed && Time.time - startedHoveringTime > hoverTimeForShow)
		{
			showed = true;
			ToolTip.Instance.SetTip(text);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		CloseTooltip();
	}

	private void CloseTooltip()
	{
		if (hovering || showed)
		{
			hovering = false;
			showed = false;
			ToolTip.Instance.HideTip();
		}
	}

	public void OnDisable()
	{
		CloseTooltip();
	}
}
