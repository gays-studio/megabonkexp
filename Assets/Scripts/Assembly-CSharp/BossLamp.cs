using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class BossLamp : MonoBehaviour
{
	private float chargeTime;

	private float chargeProgress;

	public Renderer zoneRenderer;

	public Renderer lampRenderer;

	private MaterialPropertyBlock zonePropertyBlock;

	public Color zoneColor;

	private Color startColor;

	public Material lampPostMaterial;

	public Material lampPostMaterialOff;

	private float zoneRadius;

	private static int numPlayers;

	private bool hasPlayer;

	public GameObject minimapIcon;

	public GameObject altarIcon;

	public Image circleProgress;

	public CanvasGroup circleParent;

	public AudioSource audioStart;

	public AudioSource audioLoop;

	public AudioSource audioComplete;

	public AudioSource audioAbort;

	public GameObject light;

	public GameObject lampExplosionPrefab;

	public EffectPlayer finishedFx;

	public EffectPlayer randomGoOutEffect;

	private bool charging;

	private float pitchStart;

	private float pitchEnd;

	private bool isTurnedOn;

	public static Action A_Activate;

	public static Action A_Deactivate;

	private bool wasLoopAudioPlayingWhenPaused;

	private int randomDeactivateTimeMin;

	private int randomDeactivateTimeMax;

	private float timeToDeactivate;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x234AC33) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x234AD63) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x234AE60) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public bool HasPlayer()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2346685) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234B017) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnPause(bool paused)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234B477) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Complete()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x234B205) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type BossLamp)}) and cannot be created as IL.");
	}

	public void Deactivate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2346A77) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnTriggerEnter()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x234B588) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		CheckRandomDeactivate();
	}

	private void CheckRandomDeactivate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234B686) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void ExtendRandomDeactivateTime()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234B4F1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnTriggerExit()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234B79E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public BossLamp()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x234B8B0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
