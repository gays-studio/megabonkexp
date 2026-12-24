using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
	public static class StatScaling
	{
		public static float HyperbolicScaling(float input, float maxValue = 1f, float scaling = 0.5f)
		{
			return input / (input + scaling) * maxValue;
		}

		private static float PowerScaling(float inputValue, float maxInputValue, float maxValue, float diminishingEffect)
		{
			float num = Mathf.Clamp(inputValue, 0f, maxInputValue) / maxInputValue;
			return (1f - Mathf.Pow(1f - num, diminishingEffect)) * maxValue;
		}
	}
}
