using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using UnityEngine;

namespace Utility
{
	public class RaycastUtility
	{
		public struct ConeSphere
		{
			public Vector3 pos;

			public float radius;

			public ConeSphere(Vector3 position, float radius)
			{
				pos = position;
				this.radius = radius;
			}
		}

		private static Collider[] coneCastBuffer = new Collider[EnemyManager.maxNumEnemiesPooled];

		public static Vector3 RayToGround(Vector3 pos, float maxDistance = 9999f)
		{
			return RayToGround(pos, GameManager.Instance.whatIsGround, maxDistance);
		}

		public static Vector3 RayToGround(Vector3 pos, LayerMask layerMask, float maxDistance = 9999f)
		{
			if (Physics.Raycast(new Ray(pos, Vector3.down), out var hitInfo, maxDistance, layerMask) && hitInfo.collider.gameObject.name != "WorldCollider")
			{
				return hitInfo.point;
			}
			return pos;
		}

		public static List<Collider> ConeCastAll(Vector3 origin, Vector3 direction, float maxDistance, float coneAngle)
		{
			Vector3 normalized = VectorExtensions.XZVector(direction).normalized;
			_ = Quaternion.Euler(0f, (0f - coneAngle) * 0.5f, 0f) * normalized;
			_ = Quaternion.Euler(0f, coneAngle * 0.5f, 0f) * normalized;
			List<Collider> list = new List<Collider>();
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(null, origin, maxDistance, out var buffer);
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				Vector3 normalized2 = VectorExtensions.XZVector(buffer[i].transform.position - origin).normalized;
				if (Vector3.Angle(normalized2, normalized) < coneAngle * 0.5f)
				{
					list.Add(buffer[i]);
				}
			}
			return list;
		}

		public static HashSet<Collider> ConeCastNew(Vector3 origin, Vector3 direction, float distance, float coneAngle)
		{
			HashSet<Collider> hashSet = new HashSet<Collider>();
			foreach (ConeSphere conecastPosition in GetConecastPositions(origin, direction, distance, coneAngle))
			{
				int num = Physics.OverlapSphereNonAlloc(conecastPosition.pos, conecastPosition.radius, coneCastBuffer, GameManager.Instance.whatIsEnemy);
				for (int i = 0; i < num; i++)
				{
					hashSet.Add(coneCastBuffer[i]);
				}
			}
			return hashSet;
		}

		public static List<ConeSphere> GetConecastPositions(Vector3 pos, Vector3 dir, float dist, float coneAngle)
		{
			float num = 1f;
			float num2 = Mathf.Tan(coneAngle * Mathf.Deg2Rad) * dist;
			float num3 = (num2 - num) / dist;
			List<ConeSphere> list = new List<ConeSphere>();
			float num4 = 0f;
			do
			{
				Vector3 position = pos + dir * num4;
				float num5 = num + num3 * num4;
				list.Add(new ConeSphere(position, num5));
				num4 += (num5 + num5) / (1f - num3);
			}
			while (num4 < dist);
			list.Add(new ConeSphere(pos + dir * dist, num2));
			return list;
		}
	}
}
