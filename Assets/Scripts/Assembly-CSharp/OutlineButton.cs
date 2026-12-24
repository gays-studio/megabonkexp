using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class OutlineButton : MonoBehaviour, ISelectHandler, IEventSystemHandler, IDeselectHandler
{
	public RawImage outline;

	public void OnSelect(BaseEventData eventData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2382718) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void OnDeselect(BaseEventData eventData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2382738) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
