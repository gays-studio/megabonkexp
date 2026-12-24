using Cpp2IlInjected;
using UnityEngine;

namespace ProGrids
{
	public static class PGExtensions
	{
		public static bool Contains(this Transform[] t_arr, Transform t)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220169E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float Sum(this Vector3 v)
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2201732) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public static bool InFrustum(this Camera cam, Vector3 point)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2201744) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
