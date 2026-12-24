using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableSkeletonKingStatue : BaseInteractable
{
	public EnemyData enemyData;

	public LocalizedString interactString;

	public GameObject chargeFx;

	public GameObject explodeFx;

	private Enemy myEnemy;

	private bool done;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x230CDF3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private new void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x230CF23) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnEnemyDied(Enemy enemy, DamageContainer dc)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230D04F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230D107) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SpawnEnemy()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230D1A7) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type InteractableSkeletonKingStatue)}) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230D2A8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InteractableSkeletonKingStatue()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x230D2C0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
