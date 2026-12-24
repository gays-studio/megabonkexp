using Cpp2IlInjected;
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
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2205A6D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2205B7B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void Update()
		{
		}

		public void SetEchoXp()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2205C5D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private void OnValueUpdated(int newValue)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2205CF5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private XpTier GetXpTier(int value)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x2205FE3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
