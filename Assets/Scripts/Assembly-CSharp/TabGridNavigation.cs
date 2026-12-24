using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class TabGridNavigation : MonoBehaviour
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
		GridLayoutGroup component2 = buttonsParent.GetComponent<GridLayoutGroup>();
		int num = ((component2 != null && component2.constraint == GridLayoutGroup.Constraint.FixedColumnCount) ? component2.constraintCount : ComputeRowLengthByPosition(list));
		for (int j = 0; j < list.Count; j++)
		{
			Navigation navigation = new Navigation
			{
				mode = Navigation.Mode.Explicit
			};
			int num2 = j / num;
			int num3 = j % num;
			if (j - num >= 0)
			{
				navigation.selectOnUp = list[j - num];
			}
			if (j + num < list.Count)
			{
				navigation.selectOnDown = list[j + num];
			}
			else if (num2 == Mathf.CeilToInt((float)list.Count / (float)num) - 2)
			{
				navigation.selectOnDown = list[list.Count - 1];
			}
			if (num3 > 0)
			{
				navigation.selectOnLeft = list[j - 1];
			}
			if (num3 < num - 1 && j + 1 < list.Count)
			{
				navigation.selectOnRight = list[j + 1];
			}
			if (num2 == 0)
			{
				navigation.selectOnUp = tabButton;
			}
			list[j].navigation = navigation;
		}
	}

	private int ComputeRowLengthByPosition(List<Button> buttons)
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(buttonsParent.GetComponent<RectTransform>());
		List<float> list = buttons.Select((Button b) => Mathf.Round(b.transform.localPosition.y * 100f) / 100f).Distinct().OrderByDescending((float y) => y)
			.ToList();
		if (list.Count == 0)
		{
			return 0;
		}
		float topRowY = list[0];
		return buttons.Count((Button b) => Mathf.Approximately(Mathf.Round(b.transform.localPosition.y * 100f) / 100f, topRowY));
	}
}
