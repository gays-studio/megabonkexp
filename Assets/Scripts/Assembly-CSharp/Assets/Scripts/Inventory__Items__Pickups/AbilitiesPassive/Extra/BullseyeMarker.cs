using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra
{
	public class BullseyeMarker : MonoBehaviour
	{
		private Enemy markedEnemy;

		private float doneAtTime;

		private void Awake()
		{
			Enemy.A_EnemyReleasedFromPool += OnEnemyReleasedFromPool;
			Enemy.A_EnemyDied += OnEnemyDied;
		}

		private void OnDestroy()
		{
			Enemy.A_EnemyReleasedFromPool -= OnEnemyReleasedFromPool;
			Enemy.A_EnemyDied -= OnEnemyDied;
		}

		public void Set(Enemy enemy, float duration)
		{
			gameObject.SetActive(true);
			markedEnemy = enemy;
			doneAtTime = MyTime.time + duration;
		}

		private void Update()
		{
			if (MyTime.time > doneAtTime)
			{
				Cleanup();
				return;
			}
			transform.position = markedEnemy.GetCenterPosition();
			Quaternion quaternion = Quaternion.LookRotation(-(PlayerCamera.Instance.transform.position - transform.position), Vector3.up);
			Quaternion quaternion2 = Quaternion.AngleAxis(Time.time * 90f, Vector3.forward);
			transform.rotation = quaternion * quaternion2;
		}

		private void OnEnemyReleasedFromPool(Enemy enemy)
		{
			if (enemy == markedEnemy)
			{
				Cleanup();
			}
		}

		private void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
		{
			if (enemy == markedEnemy)
			{
				Cleanup();
			}
		}

		private void Cleanup()
		{
			if (gameObject.activeInHierarchy)
			{
				gameObject.SetActive(false);
				PoolManager.Instance.bullseyePool.Release(gameObject);
			}
		}
	}
}
