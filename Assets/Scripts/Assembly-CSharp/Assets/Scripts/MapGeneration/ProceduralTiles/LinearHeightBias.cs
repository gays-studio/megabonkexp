using UnityEngine;

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{
	public class LinearHeightBias : IHeightBiasStrategy
	{
		public float CalculateBias(int x, int y, int size, float outerBiasStrength, float strictness)
		{
			Vector2 b = new Vector2((float)(size - 1) / 2f, (float)(size - 1) / 2f);
			float num = Vector2.Distance(new Vector2(x, y), b);
			float num2 = Vector2.Distance(Vector2.zero, b);
			float num3 = num / num2;
			return (1f - num3) * outerBiasStrength;
		}
	}
}
