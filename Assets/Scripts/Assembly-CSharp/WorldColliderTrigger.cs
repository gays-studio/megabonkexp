using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Managers;
using UnityEngine;

public class WorldColliderTrigger : MonoBehaviour
{
	private float maxSlopeAngle = 45f;

	private void OnCollisionStay(Collision collision)
	{
		if (collision.contacts.Length == 0 || collision.gameObject == null || (collision.gameObject.layer != LayerMask.NameToLayer("Player") && collision.gameObject.layer != LayerMask.NameToLayer("Enemy")) || collision.contactCount <= 0)
		{
			return;
		}
		ContactPoint[] contacts = collision.contacts;
		for (int i = 0; i < contacts.Length; i++)
		{
			Vector3 normal = contacts[i].normal;
			if (!IsFloor(normal))
			{
				continue;
			}
			if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
			{
				Vector3 enemySpawnPositionAroundPoint = SpawnPositions.GetEnemySpawnPositionAroundPoint(MyPlayer.Instance.playerMovement.lastGroundedPosition, 0f, 20f, 50, onlyGround: true, 5f);
				if (enemySpawnPositionAroundPoint != SpawnPositions.INVALID_POS)
				{
					MyPlayer.Instance.playerMovement.TeleportPlayerBackToBounds(enemySpawnPositionAroundPoint);
				}
			}
			else if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy") && EnemyManager.Instance.GetEnemy(collision.collider, out var enemy))
			{
				enemy.TeleportToPlayer();
			}
			break;
		}
	}

	private bool IsFloor(Vector3 v)
	{
		return Mathf.Abs(v.y + 1f) < 0.075f;
	}

	private bool IsCeiling(Vector3 v)
	{
		return Vector3.Angle(Vector3.up, v) < maxSlopeAngle;
	}
}
