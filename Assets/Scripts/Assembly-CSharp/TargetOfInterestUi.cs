using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Managers;
using UnityEngine;

public class TargetOfInterestUi : MonoBehaviour
{
	public List<TargetOfInterestPrefab> prefabs;

	private HashSet<Enemy> activeTargets;

	private List<Enemy> queuedTargets;

	private Queue<Enemy> addTargetQueue;

	private void Awake()
	{
		Enemy.A_TargetOfInterestSpawn = (Action<Enemy>)Delegate.Combine(Enemy.A_TargetOfInterestSpawn, new Action<Enemy>(OnTargetOfInterestSpawned));
		Enemy.A_EnemyReleasedFromPool = (Action<Enemy>)Delegate.Combine(Enemy.A_EnemyReleasedFromPool, new Action<Enemy>(OnEnemyReleasedFromPool));
		if (!(EnemyManager.Instance != null) || EnemyManager.Instance.enemies == null)
		{
			return;
		}
		foreach (Enemy value in EnemyManager.Instance.enemies.Values)
		{
			if (value.IsBoss())
			{
				OnTargetOfInterestSpawned(value);
			}
		}
	}

	private void OnDestroy()
	{
		Enemy.A_TargetOfInterestSpawn = (Action<Enemy>)Delegate.Remove(Enemy.A_TargetOfInterestSpawn, new Action<Enemy>(OnTargetOfInterestSpawned));
		Enemy.A_EnemyReleasedFromPool = (Action<Enemy>)Delegate.Remove(Enemy.A_EnemyReleasedFromPool, new Action<Enemy>(OnEnemyReleasedFromPool));
	}

	private void OnTargetOfInterestSpawned(Enemy enemy)
	{
		addTargetQueue.Enqueue(enemy);
	}

	private void Update()
	{
		if (!UiManager.Instance.cinematicBars.IsShowing())
		{
			for (int i = 0; i < addTargetQueue.Count; i++)
			{
				DequeueEnemies(addTargetQueue.Dequeue());
			}
		}
	}

	private void DequeueEnemies(Enemy enemy)
	{
		if (activeTargets.Count < prefabs.Count)
		{
			activeTargets.Add(enemy);
			RefreshPrefabs();
		}
		else
		{
			queuedTargets.Add(enemy);
		}
	}

	private void OnEnemyReleasedFromPool(Enemy enemy)
	{
		bool flag = false;
		if (queuedTargets.Contains(enemy))
		{
			queuedTargets.Remove(enemy);
			flag = true;
		}
		if (activeTargets.Contains(enemy))
		{
			activeTargets.Remove(enemy);
			flag = true;
		}
		if (flag)
		{
			RefreshPrefabs();
		}
	}

	private void RefreshPrefabs()
	{
		while (activeTargets.Count < prefabs.Count && queuedTargets.Count > 0)
		{
			activeTargets.Add(queuedTargets[0]);
			queuedTargets.RemoveAt(0);
		}
		for (int i = 0; i < prefabs.Count; i++)
		{
			if (i < activeTargets.Count)
			{
				prefabs[i].SetEnemy(activeTargets.ElementAt(i));
			}
			else
			{
				prefabs[i].SetEnemy(null);
			}
		}
	}

	public TargetOfInterestUi()
	{
		activeTargets = new HashSet<Enemy>();
		queuedTargets = new List<Enemy>();
		addTargetQueue = new Queue<Enemy>();
	}
}
