using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableEgg : BaseInteractable
{
	public class FrogContainer
	{
		public Transform target;

		public float lastFoundRandomPositionTime;

		public float lockDirectionUntilTime;

		public FrogContainer(Transform t)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x230FF85) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}

	public EnemyData frogEnemyData;

	public MyAchievement unlockAchievement;

	public LocalizedString localizationEgg;

	public MeshRenderer renderer;

	public Collider collider;

	public Material frogMinimapMaterial;

	private List<Enemy> frogEnemies;

	private Dictionary<Enemy, FrogContainer> frogTargets;

	public GameObject breakFx;

	private bool done;

	private float playerDistanceThreshold;

	private float edgeDistanceThreshold;

	private float lockDirectionTime;

	private float newRandomDirectionInterval;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x230F8F3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private new void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x230FA23) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230FBA5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2310067) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnEnemyReleasedFromPool(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231116E) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2311318) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override bool CanInteract()
	{
		throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x2311337) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}

	public InteractableEgg()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x231134E) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
