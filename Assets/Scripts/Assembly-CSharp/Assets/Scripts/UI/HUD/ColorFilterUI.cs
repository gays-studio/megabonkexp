using System;
using Assets.Scripts.Objects;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

namespace Assets.Scripts.UI.HUD
{
	public class ColorFilterUI : MonoBehaviour
	{
		public CanvasGroup group;

		public RawImage i_color;

		private bool usingFilter;

		private float fadeSeconds;

		private float interpValue;

		public void ResetFilter()
		{
			usingFilter = false;
		}

		private void Awake()
		{
			ColorFilter.A_FilterEnter = (Action<ColorFilter>)Delegate.Combine(ColorFilter.A_FilterEnter, new Action<ColorFilter>(OnFilterEnter));
			ColorFilter.A_FilterExit = (Action<ColorFilter>)Delegate.Combine(ColorFilter.A_FilterExit, new Action<ColorFilter>(OnFilterExit));
		}

		private void OnDestroy()
		{
			ColorFilter.A_FilterEnter = (Action<ColorFilter>)Delegate.Remove(ColorFilter.A_FilterEnter, new Action<ColorFilter>(OnFilterEnter));
			ColorFilter.A_FilterExit = (Action<ColorFilter>)Delegate.Remove(ColorFilter.A_FilterExit, new Action<ColorFilter>(OnFilterExit));
		}

		private void OnFilterEnter(ColorFilter filter)
		{
			Color color = Color.Lerp(filter.color, Color.black, 0.5f);
			color.a = 0.6f;
			i_color.color = color;
			usingFilter = true;
		}

		private void OnFilterExit(ColorFilter filter)
		{
			usingFilter = false;
		}

		private void Update()
		{
			if (usingFilter && group.alpha < 1f)
			{
				interpValue = Mathf.Min(1f, interpValue + Time.deltaTime / fadeSeconds);
				group.alpha = Easing.InOutQuad(interpValue);
			}
			else if (!usingFilter && group.alpha > 0f)
			{
				interpValue = Mathf.Max(0f, interpValue - Time.deltaTime / fadeSeconds);
				group.alpha = Easing.InOutQuad(interpValue);
			}
		}

		public ColorFilterUI()
		{
			fadeSeconds = 0.1f;
		}
	}
}
