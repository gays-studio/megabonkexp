using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AutoScrollRect : MonoBehaviour
{
	public ScrollRect scrollRect;

	public RectTransform viewport;

	public RectTransform content;

	public GameObject lastSelected;

	private void Update()
	{
		if (EventSystem.current == null || EventSystem.current.currentSelectedGameObject == null)
		{
			return;
		}
		GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
		if (currentSelectedGameObject != null && currentSelectedGameObject.transform.IsChildOf(content) && currentSelectedGameObject != lastSelected)
		{
			EnsureVisible(currentSelectedGameObject.GetComponent<RectTransform>());
			lastSelected = currentSelectedGameObject;
		}
	}

	private void EnsureVisible(RectTransform target, float padding = 20f)
	{
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(content);
		Vector3[] array = new Vector3[4];
		Vector3[] array2 = new Vector3[4];
		viewport.GetWorldCorners(array);
		target.GetWorldCorners(array2);
		Vector3 vector = viewport.InverseTransformPoint(array[1]);
		Vector3 vector2 = viewport.InverseTransformPoint(array[0]);
		Vector3 vector3 = viewport.InverseTransformPoint(array2[1]);
		Vector3 vector4 = viewport.InverseTransformPoint(array2[0]);
		float num = 0f;
		if (vector3.y > vector.y - padding)
		{
			num = vector3.y - (vector.y - padding);
		}
		else if (vector4.y < vector2.y + padding)
		{
			num = vector4.y - (vector2.y + padding);
		}
		content.anchoredPosition += new Vector2(0f, 0f - num);
		SelectionArrow.Instance.Refresh();
	}

	public void ManualRefresh()
	{
		if (lastSelected != null)
		{
			EnsureVisible(lastSelected.GetComponent<RectTransform>());
		}
	}
}
