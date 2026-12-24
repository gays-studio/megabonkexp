using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
	public static class EnemyTargeting
	{
		private static int currentBufferCount;

		private static Collider[] enemyBuffer;

		private static RaycastHit[] losBuf;

		private static EnemyScanContainer currentBufferContainer;

		private static readonly Dictionary<Type, Collider[]> buffers;

		private static readonly object nullType;

		private static readonly RaycastHit[] raycastBuffer;

		public static void Init()
		{
			GameManager.A_RunStarted += Reset;
		}

		public static void Cleanup()
		{
			GameManager.A_RunStarted -= Reset;
		}

		private static void Reset()
		{
			buffers.Clear();
		}

		public static int GetEnemiesInRadiusSafe(object owner, Vector3 pos, float range, out Collider[] buffer)
		{
			int enemiesInRadius = GetEnemiesInRadius(pos, range, out Collider[] enemies);
			Type key = (owner ?? nullType).GetType();
			if (!buffers.TryGetValue(key, out buffer))
			{
				buffer = new Collider[EnemyManager.maxNumEnemiesPooled + 1];
				buffers[key] = buffer;
			}
			for (int i = 0; i < enemiesInRadius; i++)
			{
				buffer[i] = enemies[i];
			}
			return enemiesInRadius;
		}

		public static Enemy GetEnemy(Vector3 position, float range, int projectileIndex, bool useVision, GameObject exceptObject)
		{
			float random_enemy_targeting = SaveManager.Instance.config.cfGameSettings.random_enemy_targeting;
			bool flag = ShouldPickRandom(projectileIndex, random_enemy_targeting);
			GetEnemiesInRadius(position, range, out Collider[] _);
			if (flag)
			{
				return GetRandomEnemy(enemyBuffer, currentBufferCount, position, useVision, exceptObject);
			}
			return GetTargetedEnemy(enemyBuffer, currentBufferCount, position, useVision, exceptObject);
		}

		public static Enemy GetRandomEnemyInRadius(Vector3 position, float range, bool useVision, GameObject exceptObject)
		{
			GetEnemiesInRadius(position, range, out Collider[] _);
			return GetRandomEnemy(enemyBuffer, currentBufferCount, position, useVision, exceptObject);
		}

		private static int GetEnemiesInRadius(Vector3 position, float range, out Collider[] enemies)
		{
			if (!currentBufferContainer.IsEqual(position, MyTime.time, range))
			{
				currentBufferCount = Physics.OverlapSphereNonAlloc(position, range, enemyBuffer, GameManager.Instance.whatIsEnemy, QueryTriggerInteraction.Ignore);
				currentBufferContainer.Set(position, MyTime.time, range);
			}
			enemies = enemyBuffer;
			if (currentBufferCount == 0)
			{
				return 0;
			}
			return currentBufferCount;
		}

		private static Enemy GetTargetedEnemy(Collider[] colliders, int count, Vector3 pos, bool useVision, GameObject exceptObject)
		{
			if (SaveManager.Instance.config.cfGameSettings.enemy_targeting_mode == 0)
			{
				return GetSmartEnemy(colliders, count, pos, useVision, exceptObject);
			}
			return GetClosestEnemy(colliders, count, pos, useVision, exceptObject);
		}

		private static Enemy GetSmartEnemy(Collider[] colliders, int count, Vector3 pos, bool useVision, GameObject exceptObject)
		{
			if (count == 0)
			{
				return null;
			}
			Vector3 normalized = MyPlayer.Instance.playerRenderer.transform.forward.normalized;
			Enemy result = null;
			float num = float.NegativeInfinity;
			for (int i = 0; i < count; i++)
			{
				Collider collider = colliders[i];
				if (!collider || collider.gameObject == exceptObject || !EnemyManager.Instance.GetEnemy(collider, out Enemy enemy) || enemy.IsDeadOrDyingNextFrame())
				{
					continue;
				}
				Vector3 vector = enemy.GetCenterPosition() - pos;
				float sqrMagnitude = vector.sqrMagnitude;
				if (sqrMagnitude < 0.001f)
				{
					continue;
				}
				float num2 = Mathf.Sqrt(sqrMagnitude);
				float num3 = Mathf.Max(0f, Vector3.Dot(vector.normalized, normalized));
				float num4 = 1f / (num2 + 1f) + num3 * 0.2f;
				if (num2 < 6f && num3 < 0.2f)
				{
					num4 += 2f;
				}
				if (enemy.IsBoss())
				{
					num4 += 0.5f;
				}
				if (!(num4 <= num) && (!useVision || Physics.RaycastNonAlloc(pos, vector / num2, raycastBuffer, num2, GameManager.Instance.whatIsProjectileObstruction, QueryTriggerInteraction.Ignore) <= 0))
				{
					result = enemy;
					num = num4;
				}
			}
			return result;
		}

		private static Enemy GetClosestEnemy(Collider[] colliders, int count, Vector3 pos, bool useVision, GameObject exceptObject)
		{
			Enemy result = null;
			float num = float.MaxValue;
			for (int i = 0; i < count; i++)
			{
				Collider collider = colliders[i];
				if (!collider || collider.gameObject == exceptObject || !EnemyManager.Instance.GetEnemy(collider, out Enemy enemy) || enemy.IsDeadOrDyingNextFrame())
				{
					continue;
				}
				Vector3 vector = enemy.GetCenterPosition() - pos;
				float sqrMagnitude = vector.sqrMagnitude;
				if (sqrMagnitude >= num)
				{
					continue;
				}
				if (useVision)
				{
					float num2 = Mathf.Sqrt(sqrMagnitude);
					if (num2 < 0.001f || Physics.Raycast(pos, vector.normalized, num2, GameManager.Instance.whatIsProjectileObstruction, QueryTriggerInteraction.Ignore))
					{
						continue;
					}
				}
				result = enemy;
				num = sqrMagnitude;
			}
			return result;
		}

		private static Enemy GetRandomEnemy(Collider[] colliders, int count, Vector3 pos, bool useVision, GameObject exceptObject)
		{
			if (count == 0)
			{
				return null;
			}
			int num = UnityEngine.Random.Range(0, count);
			for (int i = 0; i < count; i++)
			{
				int num2 = (num + i) % count;
				Collider collider = colliders[num2];
				if (!collider || collider.gameObject == exceptObject || !EnemyManager.Instance.GetEnemy(collider, out Enemy enemy) || enemy.IsDeadOrDyingNextFrame())
				{
					continue;
				}
				if (!useVision)
				{
					return enemy;
				}
				Vector3 vector = enemy.GetCenterPosition() - pos;
				float magnitude = vector.magnitude;
				if (!(magnitude < 0.001f) && !Physics.Raycast(pos, vector.normalized, magnitude, GameManager.Instance.whatIsProjectileObstruction, QueryTriggerInteraction.Ignore))
				{
					return enemy;
				}
			}
			return null;
		}

		private static bool ShouldPickRandom(int idx, float ratio)
		{
			if (idx <= 0)
			{
				return false;
			}
			ratio = Mathf.Clamp01(ratio);
			if (ratio <= 0f)
			{
				return false;
			}
			if (ratio >= 1f)
			{
				return true;
			}
			return Mathf.Floor((float)(idx + 1) * ratio) > Mathf.Floor((float)idx * ratio);
		}

		static EnemyTargeting()
		{
			enemyBuffer = new Collider[EnemyManager.maxNumEnemiesPooled + 1];
			losBuf = new RaycastHit[1];
			currentBufferContainer = new EnemyScanContainer(Vector3.one * -9999f, -9999f, -1f);
			buffers = new Dictionary<Type, Collider[]>();
			nullType = typeof(int);
			raycastBuffer = new RaycastHit[1];
		}
	}
}
