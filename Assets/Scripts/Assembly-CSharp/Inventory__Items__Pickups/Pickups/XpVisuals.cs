using UnityEngine;

namespace Inventory__Items__Pickups.Pickups
{
	public class XpVisuals : MonoBehaviour
	{
		private enum XpTier
		{
			Low = 0,
			Medium = 10,
			High = 50
		}

		public ParticleSystem ps;

		private ParticleSystem.MainModule psMain;

		public Pickup pickup;

		public Color c_low;

		public Color c_mid;

		public Color c_high;

		public Color c_echo;

		private XpTier currentXpTier;

		private void Awake()
		{
			pickup.A_ValueUpdated += OnValueUpdated;
			psMain = ps.main;
		}

		private void OnDestroy()
		{
			pickup.A_ValueUpdated -= OnValueUpdated;
		}

		private void Update()
		{
		}

		public void SetEchoXp()
		{
			psMain.startColor = c_echo;
		}

		private void OnValueUpdated(int newValue)
		{
			XpTier xpTier = GetXpTier(newValue);
			if (xpTier != currentXpTier)
			{
				currentXpTier = xpTier;
				switch (xpTier)
				{
				case XpTier.Low:
					psMain.startColor = c_low;
					base.transform.localScale = Vector3.one;
					break;
				case XpTier.Medium:
					psMain.startColor = c_mid;
					base.transform.localScale = Vector3.one * 1.25f;
					break;
				case XpTier.High:
					psMain.startColor = c_high;
					base.transform.localScale = Vector3.one * 1.5f;
					break;
				}
			}
		}

		private XpTier GetXpTier(int value)
		{
			if (value < 10)
			{
				return XpTier.Low;
			}
			if (value < 50)
			{
				return XpTier.Medium;
			}
			return XpTier.High;
		}
	}
}
