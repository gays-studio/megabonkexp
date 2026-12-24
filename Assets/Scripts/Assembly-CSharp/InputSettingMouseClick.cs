using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

public class InputSettingMouseClick : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerEnterHandler
{
	public int index;

	public InputSettingNew inputSettingNew;

	public void OnPointerClick(PointerEventData eventData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x219F5EB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void OnPointerDown(PointerEventData eventData)
	{
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
	}
}
