using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableDesertGrave : BaseInteractable
{
	public EnemyData enemyData;

	public LocalizedString interactString;

	public GameObject chargeFx;

	public GameObject explodeFx;

	private Enemy myEnemy;

	private bool done;

	public ShrineSpawnAnimation nextShrine;

	public float speedMultiplier;

	public float sizeMultiplier;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2307793) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private new void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23078C3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnEnemyDied(Enemy enemy, DamageContainer dc)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2307A0C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2307CF7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SpawnEnemy()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2307D97) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type InteractableDesertGrave)}) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2307EC8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InteractableDesertGrave()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2307EF1) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
