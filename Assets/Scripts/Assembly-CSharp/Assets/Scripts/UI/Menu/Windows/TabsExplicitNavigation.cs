using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI.Menu.Windows
{
	public class TabsExplicitNavigation : MonoBehaviour
	{
		private enum NavDirection
		{
			Up = 0,
			Down = 1,
			Left = 2,
			Right = 3
		}

		public Selectable topButton;

		public Selectable[] bottomButtons;

		public Transform content;

		public bool manualRefresh;

		private void Start()
		{
			if (!manualRefresh)
			{
				Refresh();
			}
		}

		public void Refresh()
		{
			List<Selectable> list = new List<Selectable>();
			for (int i = 0; i < content.childCount; i++)
			{
				if (content.GetChild(i).gameObject.activeSelf)
				{
					Selectable component = content.GetChild(i).GetComponent<Selectable>();
					if (component != null)
					{
						list.Add(component);
					}
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			if (topButton != null)
			{
				SetNavigation(topButton, list[0], NavDirection.Down);
			}
			for (int j = 0; j < list.Count - 1; j++)
			{
				SetNavigation(list[j], list[j + 1], NavDirection.Down);
			}
			Navigation navigation = list[list.Count - 1].navigation;
			navigation.selectOnDown = null;
			list[list.Count - 1].navigation = navigation;
			if (bottomButtons == null || bottomButtons.Length == 0)
			{
				return;
			}
			Selectable[] array = bottomButtons;
			foreach (Selectable selectable in array)
			{
				if (selectable.gameObject.activeInHierarchy)
				{
					SetNavigation(list[list.Count - 1], selectable, NavDirection.Down);
				}
			}
		}

		private void SetNavigation(Selectable parent, Selectable toButton, NavDirection direction)
		{
			Navigation navigation = parent.navigation;
			Navigation navigation2 = toButton.navigation;
			switch (direction)
			{
			case NavDirection.Up:
				navigation.selectOnUp = toButton;
				navigation2.selectOnDown = parent;
				break;
			case NavDirection.Down:
				navigation.selectOnDown = toButton;
				navigation2.selectOnUp = parent;
				break;
			case NavDirection.Left:
				navigation.selectOnLeft = toButton;
				break;
			case NavDirection.Right:
				navigation.selectOnRight = toButton;
				break;
			}
			parent.navigation = navigation;
			toButton.navigation = navigation2;
		}
	}
}
