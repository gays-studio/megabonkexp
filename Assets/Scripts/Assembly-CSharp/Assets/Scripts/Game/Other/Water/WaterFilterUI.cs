using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Game.Other.Water
{
	public class WaterFilterUI : MonoBehaviour
	{
		public CanvasGroup group;

		public RawImage i_color;

		private bool usingFilter;

		private float fadeSeconds = 0.06f;

		private void Awake()
		{
			global::Water.A_CameraEnterWater = (Action<global::Water>)Delegate.Combine(global::Water.A_CameraEnterWater, new Action<global::Water>(OnFilterEnter));
			global::Water.A_CameraExitWater = (Action<global::Water>)Delegate.Combine(global::Water.A_CameraExitWater, new Action<global::Water>(OnFilterExit));
		}

		private void OnDestroy()
		{
			global::Water.A_CameraEnterWater = (Action<global::Water>)Delegate.Remove(global::Water.A_CameraEnterWater, new Action<global::Water>(OnFilterEnter));
			global::Water.A_CameraExitWater = (Action<global::Water>)Delegate.Remove(global::Water.A_CameraExitWater, new Action<global::Water>(OnFilterExit));
		}

		private void OnFilterEnter(global::Water filter)
		{
			Color color = Color.Lerp(filter.color, Color.black, 0.6f);
			color.a = 0.6f;
			i_color.color = color;
			usingFilter = true;
		}

		private void OnFilterExit(global::Water filter)
		{
			usingFilter = false;
		}

		private void Update()
		{
			if (usingFilter && group.alpha < 1f)
			{
				group.alpha += Time.deltaTime / fadeSeconds;
			}
			else if (!usingFilter && group.alpha > 0f)
			{
				group.alpha -= Time.deltaTime / fadeSeconds;
			}
		}
	}
}
