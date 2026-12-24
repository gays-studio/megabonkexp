using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Objects
{
	public class ColorFilter : MonoBehaviour
	{
		public Color color;

		public static Action<ColorFilter> A_FilterEnter;

		public static Action<ColorFilter> A_FilterExit;

		private void OnTriggerEnter(Collider c)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2249505) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnTriggerExit(Collider c)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22495A5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
