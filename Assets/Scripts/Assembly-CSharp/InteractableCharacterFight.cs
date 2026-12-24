using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableCharacterFight : BaseInteractable
{
	public CharacterData character;

	public EnemyData enemyData;

	private bool done;

	public LocalizedString interactString;

	public GameObject chargeFx;

	public GameObject explodeFx;

	public Material enemyMat2;

	public Enemy myEnemy;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2304F63) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private new void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2305093) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnEnemyDied(Enemy enemy, DamageContainer dc)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23051BA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2305344) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SpawnEnemy()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2305422) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type InteractableCharacterFight)}) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23056D8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InteractableCharacterFight()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23056F0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
