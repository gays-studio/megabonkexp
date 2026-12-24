using TMPro;
using UnityEngine;

namespace Assets.Scripts.Utility
{
	public class MyStringUtil
	{
		public static string ShowOnlyDecimals(float number)
		{
			float num = Mathf.Round(number * 100f) / 100f;
			float num2 = Mathf.Floor(num);
			if (Mathf.Approximately(num, num2))
			{
				return num2.ToString();
			}
			float num3 = Mathf.Round(num * 10f) / 10f;
			if (Mathf.Approximately(num, num3))
			{
				return num3.ToString("0.0");
			}
			return num.ToString("0.00");
		}

		public static void ApplyEllipsisIfTruncated(TextMeshProUGUI tmp)
		{
			if (tmp == null)
			{
				return;
			}
			string text = tmp.text;
			tmp.ForceMeshUpdate();
			if (!tmp.isTextTruncated)
			{
				return;
			}
			int num = 0;
			int num2 = text.Length;
			int length = 0;
			while (num <= num2)
			{
				int num3 = (num + num2) / 2;
				tmp.text = text.Substring(0, num3) + "...";
				tmp.ForceMeshUpdate();
				if (tmp.isTextTruncated)
				{
					num2 = num3 - 1;
				}
				else
				{
					length = num3;
					num = num3 + 1;
				}
			}
			tmp.text = text.Substring(0, length) + "...";
		}
	}
}
