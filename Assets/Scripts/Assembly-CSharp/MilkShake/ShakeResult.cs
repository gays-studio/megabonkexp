using Cpp2IlInjected;
using UnityEngine;

namespace MilkShake
{
	public struct ShakeResult
	{
		public Vector3 PositionShake;

		public Vector3 RotationShake;

		public static ShakeResult operator +(ShakeResult a, ShakeResult b)
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x220314A) is corrupt (Return value is missing) and cannot be created as IL.");
		}
	}
}
