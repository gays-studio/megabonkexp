using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableCoffin : BaseInteractable
{
	public const int numCoffins = 4;

	public GameObject rayFx;

	public Animator coffinAnimator;

	public LocalizedString interactString;

	public Transform bossSpawnPos;

	public GameObject zone;

	public GameObject minimapIcon;

	public GameObject keyPickup;

	public AudioSource ambience;

	private static int currentGhostIndex;

	private HashSet<Enemy> minibossEnemies;

	private static bool hasActiveFight;

	private bool interacted;

	[Header("Animating and FX")]
	public AudioSource audio;

	public ParticleSystem[] stormParticles;

	public MeshRenderer fogOfWarRenderer;

	public GameObject zoneCollider;

	public GameObject zoneRenderer;

	private Material fogOfWarMaterial;

	private float fogIntensityDefault;

	private float fogIntensityNew;

	private Color fogColorDefault;

	private Color fogColorNew;

	private float audioVolume;

	private float fadeOverTime;

	private float fadeZoneTime;

	private float fadeTime;

	private bool isActive;

	private bool startedAnimating;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2305783) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private new void Start()
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x23059FA) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	private new void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2305B69) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2305D82) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnEnemyDied(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2306117) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private void OnKeyPickedUp()
	{
	}

	private void OnZoneCharged()
	{
	}

	private void OnInteracted(BaseInteractable interactable, bool succeess)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2306297) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2306488) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override bool CanInteract()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23064C7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public EnemyData GetEnemyData()
	{
		throw new AnalysisFailedException("An action of type AddRegToRegAction at (0x2305FFD) is corrupt (Missing an argument) and cannot be created as IL.");
	}

	public void FadeIn()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x230652F) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void FadeOut()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2306402) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2306A99) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InteractableCoffin()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2306E09) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
