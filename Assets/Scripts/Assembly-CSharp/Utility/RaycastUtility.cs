using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace Utility
{
	public class RaycastUtility
	{
		public struct ConeSphere
		{
			public Vector3 pos;

			public float radius;

			public ConeSphere(Vector3 position, float radius) : this()
			{
			}
		}

		private static Collider[] coneCastBuffer;

		public static Vector3 RayToGround(Vector3 pos, float maxDistance = 9999f)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2203355) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
		}

		public static Vector3 RayToGround(Vector3 pos, LayerMask layerMask, float maxDistance = 9999f)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22034F8) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public static List<Collider> ConeCastAll(Vector3 origin, Vector3 direction, float maxDistance, float coneAngle)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22036AF) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static HashSet<Collider> ConeCastNew(Vector3 origin, Vector3 direction, float distance, float coneAngle)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2203D72) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static List<ConeSphere> GetConecastPositions(Vector3 pos, Vector3 dir, float dist, float coneAngle)
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x22041E6) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
		}

		static RaycastUtility()
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x22044E4) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}
	}
}
