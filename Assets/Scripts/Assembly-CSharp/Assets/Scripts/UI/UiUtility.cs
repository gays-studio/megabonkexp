using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
	public static class UiUtility
	{
		public static void RebuildUi(Transform root)
		{
			LayoutGroup[] componentsInChildren = root.GetComponentsInChildren<LayoutGroup>();
			for (int num = componentsInChildren.Length - 1; num >= 0; num--)
			{
				componentsInChildren[num].CalculateLayoutInputHorizontal();
				componentsInChildren[num].CalculateLayoutInputVertical();
				LayoutRebuilder.ForceRebuildLayoutImmediate(componentsInChildren[num].transform as RectTransform);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(root.GetComponent<RectTransform>());
		}
	}
}
