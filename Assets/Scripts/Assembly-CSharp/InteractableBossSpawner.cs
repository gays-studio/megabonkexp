using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

public class InteractableBossSpawner : BaseInteractable
{
	public GameObject minimapIcon;

	private List<Enemy> bossEnemies;

	public static Action A_BossSpawned;

	public static Action<bool> A_BossDefeated;

	public static Action<int> A_NumBossesDefeated;

	public GameObject preventObjectsSpawningHere;

	public GameObject portal;

	private int numBossesDefeated;

	public GameObject bossCurseFx;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2303E49) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private new void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2304069) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private new void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2304200) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnEnemyReleasedFromPool(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2304299) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private bool CanSpawnPortal()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230465D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230477F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnInteractable(BaseInteractable interactable, bool success)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2304A90) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2304B30) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public InteractableBossSpawner()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2304B40) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
