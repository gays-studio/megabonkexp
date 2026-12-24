using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.MapGeneration
{
	public static class MapInfo
	{
		public static Vector3 mapBoundsLower;

		public static Vector3 mapBoundsUpper;

		public static Vector3 mapCenter;

		public static Vector3 mapSize;

		public static float DespawnEnemyHeight()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2250C4D) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		static MapInfo()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x2250CAB) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
		}
	}
}
