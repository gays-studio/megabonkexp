using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Game.Spawning
{
	public static class SpawnPositions
	{
		public static Vector3 INVALID_POS;

		private static RaycastHit[] spherecastBuffer;

		private static float nextFindBoundsTime;

		private static float minX;

		private static float minZ;

		private static float maxX;

		private static float maxZ;

		private static List<RaycastHit> myRaycastAllBuffer;

		private static RaycastHit[] myRaycastAllArrayBuffer;

		private static string layerNoSpawnArea;

		private static string layerCameraIgnore;

		private static string layerWater;

		private static string layerObject;

		private static string layerGround;

		private static string tagIgnore;

		public static Vector3 GetEnemySpawnPosition(EnemyData enemyData, int attempts = 50, bool useDirectionBias = true, float maxDistance = 3.4028235E+38f)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22B584D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static Vector3 GetPositionAroundPlayer(float maxDistance)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22AE45E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static Vector3 GetEnemySpawnPositionTest(EnemyData enemyData, int attempts = 50)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22B65D8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void GetSpawnDistances(out float min, out float max)
		{
			throw new AnalysisFailedException("Writing IL for DivideRegByGlobalAction is not implemented.");
		}

		private static void FindBounds()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22B6CA4) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private static Vector3 GetEnemySpawnPositionBiased(EnemyData enemyData, float playerDirectionBias, int attempts = 50, float maxDistance = 3.4028235E+38f)
		{
			throw new AnalysisFailedException("Writing IL for DivideRegByGlobalAction is not implemented.");
		}

		private static RaycastHit[] MyRaycastAll(Vector3 origin, Vector3 dir, int layerMask, float maxDistance = 9999f, int maxHits = 10)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22B7468) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static Vector3 GetEnemySpawnPositionAroundPoint(Vector3 pos, float minRadius, float maxRadius, int attempts = 50, bool onlyGround = false, float fromHeight = 999f)
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x22B7DA5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static Vector3 SampleBiasedDirection(Vector3 biasedTowards, float bias)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22B7134) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private static Vector3 GetPlayerMovementDirection()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22B708B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static Vector3 GetPositionAroundPoint(Vector3 center, float minRadius, float maxRadius, float spherecastRadius, int attempts = 50)
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x22B818C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static Vector3 GetObjectSpawnPosition(Vector3 center, Vector3 size, float checkRadius, int layerMask, out Vector3 normal, int attempts = 50, bool onlyUseGroundLayer = true, bool debug = false, bool canSpawnInWater = false, float maxSlopeAngle = 44f, float extraRayFromHeight = 0f)
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x22B8CBC) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
		}

		private static bool TryGetPosition(Vector3 pos, float checkRadius, int layerMask, out Vector3 hitPoint, out Vector3 normal, bool onlyUseGroundLayer = true, bool canSpawnInWater = false, float maxSlopeAngle = 90f)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22B8575) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (4)) and cannot be created as IL.");
		}

		public static RaycastHit FindHitClosestToPlayerY(RaycastHit[] hits, out bool foundPosition, bool canChooseObject = true)
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x22B77B3) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		public static Vector3 PredictPlayerPosition(float time)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22B6FA8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static Vector3 GetRandomSpawnPositionOnMap(float extraHeight = 0f)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22B953E) is corrupt (Found null operand in Arguments: []) and cannot be created as IL.");
		}

		static SpawnPositions()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22B965A) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
