using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

public class TargetOfInterestUi : MonoBehaviour
{
	public List<TargetOfInterestPrefab> prefabs;

	private HashSet<Enemy> activeTargets;

	private List<Enemy> queuedTargets;

	private Queue<Enemy> addTargetQueue;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x237E2AC) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x237E721) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnTargetOfInterestSpawned(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237E693) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237E90B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void DequeueEnemies(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x237E9CE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnEnemyReleasedFromPool(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237EC74) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private void RefreshPrefabs()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x237EAF5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public TargetOfInterestUi()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x237ED69) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
