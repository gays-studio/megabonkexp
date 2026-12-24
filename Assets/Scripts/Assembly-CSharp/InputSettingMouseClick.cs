using UnityEngine;
using UnityEngine.EventSystems;

public class InputSettingMouseClick : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerEnterHandler
{
	public int index;

	public InputSettingNew inputSettingNew;

	public void OnPointerClick(PointerEventData eventData)
	{
		inputSettingNew.ForceListen(index);
	}

	public void OnPointerDown(PointerEventData eventData)
	{
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
	}
}
