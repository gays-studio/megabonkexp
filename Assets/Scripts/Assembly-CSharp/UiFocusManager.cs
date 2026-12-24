using UnityEngine;
using UnityEngine.EventSystems;

public class UiFocusManager : MonoBehaviour
{
	private GameObject lastSelected;

	private void Update()
	{
		if (EventSystem.current.currentSelectedGameObject != null)
		{
			lastSelected = EventSystem.current.currentSelectedGameObject;
		}
		else if (lastSelected != null && Input.GetMouseButtonDown(0))
		{
			EventSystem.current.SetSelectedGameObject(lastSelected);
		}
	}
}
