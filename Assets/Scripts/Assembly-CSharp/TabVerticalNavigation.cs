using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TabVerticalNavigation : MonoBehaviour
{
	public GameObject buttonsParent;

	public void Set(Button tabButton)
	{
		List<Button> list = new List<Button>();
		for (int i = 0; i < buttonsParent.transform.childCount; i++)
		{
			Button component = buttonsParent.transform.GetChild(i).GetComponent<Button>();
			if (component != null && component.gameObject.activeSelf)
			{
				list.Add(component);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			Navigation navigation = new Navigation
			{
				mode = Navigation.Mode.Explicit
			};
			if (j > 0)
			{
				navigation.selectOnUp = list[j - 1];
			}
			else
			{
				navigation.selectOnUp = tabButton;
			}
			if (j < list.Count - 1)
			{
				navigation.selectOnDown = list[j + 1];
			}
			list[j].navigation = navigation;
		}
	}
}
