using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class ChargeShrine : BaseInteractable
{
	private float chargeTime;

	private float currentChargeTime;

	private float chargeProgress;

	public Renderer zoneRenderer;

	public Renderer meshRenderer;

	public Transform runeStone;

	private MaterialPropertyBlock zonePropertyBlock;

	private MaterialPropertyBlock rendererPropertyBlock;

	private Color zoneColor;

	private Color startColor;

	public GameObject minimapIcon;

	public Image circleProgress;

	public CanvasGroup circleParent;

	public AudioSource audioStart;

	public AudioSource audioLoop;

	public AudioSource audioComplete;

	public AudioSource audioAbort;

	public GameObject finishParticles;

	public GameObject altarIcon;

	public GameObject healingZone;

	private bool notInterrupted;

	public static Action A_ChargeShrineSpawned;

	public static Action<bool> A_Charged;

	private float goldChance;

	public Material goldMaterial;

	private bool wasLoopAudioPlayingWhenPaused;

	private float pitchStart;

	private float pitchEnd;

	private bool completed;

	private float rewardTime;

	private bool rewardGiven;

	public static ChargeShrine lastRewardShrine;

	private bool charging;

	private float volumeWhenExit;

	public static string debugName;

	public bool isGolden
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22FC916) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FC97D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private new void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22FCB33) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private new void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FCC56) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type ChargeShrine)}) and cannot be created as IL.");
	}

	private void FindChargeTime()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FD1B8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FD325) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnPause(bool paused)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FDB57) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Complete()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22FD80A) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void ScorePopup()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FDDD4) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void Reward()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FD706) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnTriggerEnter()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22FDE18) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnTriggerExit()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FDF08) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override bool Interact()
	{
		return 0 != 0;
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22FDF98) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.Il2CppString) and cannot be created as IL.");
	}

	public override bool CanInteract()
	{
		return 0 != 0;
	}

	public override bool ShowInDebug()
	{
		return true;
	}

	public override string GetDebugName()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FDFDB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public ChargeShrine()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22FE03E) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static ChargeShrine()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22FE0C8) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}
}
