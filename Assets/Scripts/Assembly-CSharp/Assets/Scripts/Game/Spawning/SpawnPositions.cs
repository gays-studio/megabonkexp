using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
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
			float num = MyPlayer.Instance.GetSpawnDirectionBias();
			if (!useDirectionBias)
			{
				num = 0f;
			}
			return GetEnemySpawnPositionBiased(enemyData, num, attempts, maxDistance);
		}

		public static Vector3 GetPositionAroundPlayer(float maxDistance)
		{
			return GetEnemySpawnPositionBiased(null, 0f, 50, maxDistance);
		}

		public static Vector3 GetEnemySpawnPositionTest(EnemyData enemyData, int attempts = 50)
		{
			Vector3 position = MyPlayer.Instance.playerMovement.GetRb().position;
			for (int i = 0; i < attempts; i++)
			{
				Vector3 normalized = VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere).normalized;
				float num = UnityEngine.Random.Range(10f, 30f);
				Vector3 origin = position + normalized * num + Vector3.up * 30f;
				if (Physics.SphereCastNonAlloc(new Ray(origin, Vector3.down), 0.5f, spherecastBuffer, 9999f, GameManager.Instance.whatIsGround) > 0)
				{
					RaycastHit raycastHit = spherecastBuffer[0];
					if (raycastHit.collider.gameObject.layer == LayerMask.NameToLayer(layerGround))
					{
						return raycastHit.point;
					}
				}
			}
			return INVALID_POS;
		}

		private static void GetSpawnDistances(out float min, out float max)
		{
			float num = Mathf.Clamp(1f + MyTime.runTimer / 60f * 0.04f, 1f, 2f);
			min = 20f * num;
			max = 40f * num;
		}

		private static void FindBounds()
		{
			if (GameManager.Instance.isCrypt || (RsgController.Instance != null && RsgController.Instance.roomBoss.gameObject.activeInHierarchy))
			{
				maxX = 9999f;
				maxZ = 9999f;
				minX = -9999f;
				minZ = -9999f;
				return;
			}
			maxX = Mathf.Max(MapInfo.mapBoundsUpper.x - 2f, MyPlayer.Instance.transform.position.x - 25f);
			minX = Mathf.Min(MapInfo.mapBoundsLower.x + 2f, MyPlayer.Instance.transform.position.x + 25f);
			maxZ = Mathf.Max(MapInfo.mapBoundsUpper.z - 2f, MyPlayer.Instance.transform.position.z - 25f);
			minZ = Mathf.Min(MapInfo.mapBoundsLower.z + 2f, MyPlayer.Instance.transform.position.z + 25f);
		}

		private static Vector3 GetEnemySpawnPositionBiased(EnemyData enemyData, float playerDirectionBias, int attempts = 50, float maxDistance = 3.4028235E+38f)
		{
			if (MyTime.time > nextFindBoundsTime)
			{
				nextFindBoundsTime = MyTime.time + 0.1f;
				FindBounds();
			}
			GetSpawnDistances(out var min, out var max);
			if (maxDistance != float.MaxValue)
			{
				max = Mathf.Min(max, maxDistance);
				min = Mathf.Min(min, maxDistance);
			}
			Vector3 vector = PredictPlayerPosition(Enemy.defaultTeleportTime);
			Vector3 vector2 = GetPlayerMovementDirection().normalized;
			vector2.y = 0f;
			if (vector2 == Vector3.zero)
			{
				vector2 = UnityEngine.Random.onUnitSphere;
				vector2.y = 0f;
				vector2.Normalize();
			}
			playerDirectionBias = Mathf.Clamp(playerDirectionBias, 0f, 0.96f);
			for (int i = 0; i < attempts; i++)
			{
				Vector3 normalized = VectorExtensions.XZVector(SampleBiasedDirection(vector2, playerDirectionBias)).normalized;
				float num = UnityEngine.Random.Range(min, max);
				Vector3 origin = vector + normalized * num + Vector3.up * 999f;
				if (origin.x > maxX)
				{
					origin.x = maxX;
				}
				else if (origin.x < minX)
				{
					origin.x = minX;
				}
				if (origin.z > maxZ)
				{
					origin.z = maxZ;
				}
				else if (origin.z < minZ)
				{
					origin.z = minZ;
				}
				RaycastHit[] hits = MyRaycastAll(origin, Vector3.down, GameManager.Instance.whatIsGroundAndObjects);
				RaycastHit raycastHit = FindHitClosestToPlayerY(hits, out var foundPosition, canChooseObject: false);
				if (foundPosition)
				{
					return raycastHit.point;
				}
			}
			return INVALID_POS;
		}

		private static RaycastHit[] MyRaycastAll(Vector3 origin, Vector3 dir, int layerMask, float maxDistance = 9999f, int maxHits = 10)
		{
			myRaycastAllBuffer.Clear();
			float num = 0f;
			while (Physics.Raycast(origin, dir, out var hitInfo, maxDistance - num, layerMask))
			{
				myRaycastAllBuffer.Add(hitInfo);
				if (myRaycastAllBuffer.Count >= maxHits)
				{
					break;
				}
				origin = hitInfo.point + dir * 0.01f;
				num += hitInfo.distance;
				if (num >= maxDistance)
				{
					break;
				}
			}
			myRaycastAllArrayBuffer = myRaycastAllBuffer.ToArray();
			return myRaycastAllArrayBuffer;
		}

		public static Vector3 GetEnemySpawnPositionAroundPoint(Vector3 pos, float minRadius, float maxRadius, int attempts = 50, bool onlyGround = false, float fromHeight = 999f)
		{
			for (int i = 0; i < attempts; i++)
			{
				float num = UnityEngine.Random.Range(minRadius, maxRadius);
				Vector3 normalized = VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere).normalized;
				Vector3 origin = pos + normalized * num + Vector3.up * 999f;
				LayerMask layerMask = onlyGround ? GameManager.Instance.whatIsGround : GameManager.Instance.whatIsGroundAndObjects;
				if (Physics.SphereCast(origin, 0.5f, Vector3.down, out var hitInfo, 9999f, layerMask) && !hitInfo.collider.CompareTag(tagIgnore))
				{
					return hitInfo.point;
				}
			}
			return INVALID_POS;
		}

		private static Vector3 SampleBiasedDirection(Vector3 biasedTowards, float bias)
		{
			if (bias <= 0f)
			{
				return UnityEngine.Random.onUnitSphere;
			}
			if (bias >= 1f)
			{
				return biasedTowards;
			}
			float num = Mathf.Pow(UnityEngine.Random.value, bias * 10f);
			float num2 = Mathf.Lerp(1f, -1f, num);
			float f = Mathf.Acos(num2);
			float num3 = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
			float num4 = Mathf.Sin(f);
			Vector3 vector = new Vector3(Mathf.Cos(num3) * num4, Mathf.Sin(num3) * num4, num2);
			return (Quaternion.FromToRotation(Vector3.forward, biasedTowards) * vector).normalized;
		}

		private static Vector3 GetPlayerMovementDirection()
		{
			return MyPlayer.Instance.GetAverageMovingDirection();
		}

		public static Vector3 GetPositionAroundPoint(Vector3 center, float minRadius, float maxRadius, float spherecastRadius, int attempts = 50)
		{
			for (int i = 0; i < attempts; i++)
			{
				Vector3 normalized = VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere).normalized;
				float num = UnityEngine.Random.Range(minRadius, maxRadius);
				Vector3 pos = center + normalized * num + Vector3.up * 999f;
				if (TryGetPosition(pos, spherecastRadius, GameManager.Instance.whatIsGroundAndObjects, out var hitPoint, out _))
				{
					return hitPoint;
				}
			}
			return center;
		}

		public static Vector3 GetObjectSpawnPosition(Vector3 center, Vector3 size, float checkRadius, int layerMask, out Vector3 normal, int attempts = 50, bool onlyUseGroundLayer = true, bool debug = false, bool canSpawnInWater = false, float maxSlopeAngle = 44f, float extraRayFromHeight = 0f)
		{
			float maxDistance = 9999f + extraRayFromHeight;
			for (int i = 0; i < attempts; i++)
			{
				float x = center.x + UnityEngine.Random.Range(-1f, 1f) * (size.x * 0.5f);
				float z = center.z + UnityEngine.Random.Range(-1f, 1f) * (size.z * 0.5f);
				float y = center.y + size.y + 999f;
				Vector3 vector = new Vector3(x, y, z) + Vector3.up * extraRayFromHeight;
				if ((!canSpawnInWater && Physics.Raycast(vector, Vector3.down, out var hitInfo, maxDistance) && hitInfo.collider.gameObject.layer == LayerMask.NameToLayer(layerWater)) || !Physics.SphereCast(new Ray(vector, Vector3.down), checkRadius, out var hitInfo2, maxDistance, layerMask) || hitInfo2.collider == null || hitInfo2.collider.CompareTag(tagIgnore) || hitInfo2.collider.CompareTag(layerNoSpawnArea) || (onlyUseGroundLayer && hitInfo2.collider.gameObject.layer != LayerMask.NameToLayer(layerGround)) || Vector3.Angle(Vector3.up, hitInfo2.normal) > maxSlopeAngle)
				{
					continue;
				}
				normal = hitInfo2.normal;
				return hitInfo2.point;
			}
			normal = Vector3.zero;
			return INVALID_POS;
		}

		private static bool TryGetPosition(Vector3 pos, float checkRadius, int layerMask, out Vector3 hitPoint, out Vector3 normal, bool onlyUseGroundLayer = true, bool canSpawnInWater = false, float maxSlopeAngle = 90f)
		{
			hitPoint = Vector3.zero;
			normal = Vector3.zero;
			if (!canSpawnInWater && Physics.Raycast(pos, Vector3.down, out var hitInfo, 9999f) && hitInfo.collider.gameObject.layer == LayerMask.NameToLayer(layerWater))
			{
				return false;
			}
			if (!Physics.SphereCast(new Ray(pos, Vector3.down), checkRadius, out var hitInfo2, 9999f, layerMask))
			{
				return false;
			}
			if (hitInfo2.collider == null)
			{
				return false;
			}
			if (hitInfo2.collider.CompareTag(tagIgnore))
			{
				return false;
			}
			if (hitInfo2.collider.CompareTag(layerNoSpawnArea))
			{
				return false;
			}
			if (onlyUseGroundLayer && hitInfo2.collider.gameObject.layer != LayerMask.NameToLayer(layerGround))
			{
				return false;
			}
			if (Vector3.Angle(Vector3.up, hitInfo2.normal) > maxSlopeAngle)
			{
				return false;
			}
			normal = hitInfo2.normal;
			hitPoint = hitInfo2.point;
			return true;
		}

		public static RaycastHit FindHitClosestToPlayerY(RaycastHit[] hits, out bool foundPosition, bool canChooseObject = true)
		{
			foundPosition = false;
			if (MapController.currentMap.mapType == EMapType.ProceduralMesh || MapController.IsFinalBossStage())
			{
				int num = 0;
				float num2 = float.NegativeInfinity;
				for (int i = 0; i < hits.Length; i++)
				{
					if (!hits[i].collider.CompareTag(tagIgnore) && !hits[i].collider.CompareTag(layerCameraIgnore))
					{
						if (hits[i].point.y > num2)
						{
							num2 = hits[i].point.y;
							num = i;
						}
						foundPosition = true;
					}
				}
				if (foundPosition)
				{
					return hits[num];
				}
				return default(RaycastHit);
			}
			float y = MyPlayer.Instance.transform.position.y;
			int num3 = 0;
			float num4 = float.PositiveInfinity;
			for (int j = 0; j < hits.Length; j++)
			{
				if (hits[j].collider.CompareTag(tagIgnore) || hits[j].collider.CompareTag(layerCameraIgnore))
				{
					continue;
				}
				if (hits[j].collider.gameObject.layer == LayerMask.NameToLayer(layerObject))
				{
					if (canChooseObject)
					{
						foundPosition = true;
						return hits[j];
					}
					foundPosition = false;
					return default(RaycastHit);
				}
				float num5 = Mathf.Abs(hits[j].point.y - y);
				if (num5 < num4)
				{
					num4 = num5;
					num3 = j;
				}
			}
			foundPosition = num4 < float.PositiveInfinity && hits.Length != 0;
			if (hits.Length != 0)
			{
				return hits[num3];
			}
			return default(RaycastHit);
		}

		public static Vector3 PredictPlayerPosition(float time)
		{
			Rigidbody rb = MyPlayer.Instance.playerMovement.GetRb();
			return rb.position + rb.velocity * time;
		}

		public static Vector3 GetRandomSpawnPositionOnMap(float extraHeight = 0f)
		{
			Vector3 normal;
			return GetObjectSpawnPosition(MapInfo.mapCenter, MapInfo.mapSize, 0.5f, GameManager.Instance.whatIsGroundAndObjects, out normal, 999, onlyUseGroundLayer: true, debug: false, canSpawnInWater: false, 44f, extraHeight);
		}

		static SpawnPositions()
		{
			INVALID_POS = new Vector3(69.69f, 69.69f, 69.69f);
			spherecastBuffer = new RaycastHit[99];
			myRaycastAllBuffer = new List<RaycastHit>();
			layerNoSpawnArea = "NoSpawnArea";
			layerCameraIgnore = "CameraIgnore";
			layerWater = "Water";
			layerObject = "Object";
			layerGround = "Ground";
			tagIgnore = "Ignore";
		}
	}
}
