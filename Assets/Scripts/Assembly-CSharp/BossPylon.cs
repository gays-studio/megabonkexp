using System;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class BossPylon : MonoBehaviour
{
	private Vector3 startPosition;

	private float chargeTime;

	private float chargeProgress;

	private MaterialPropertyBlock zonePropertyBlock;

	public Renderer zoneRenderer;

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

	public static Action<BossPylon> A_Charged;

	private Enemy boss;

	public LineRenderer laser;

	private int arcPointCount;

	private float arcHeight;

	private float moveTime;

	private Vector3 fromPos;

	private Vector3 toPos;

	public ParticleSystem moveFx;

	private float height;

	private float moveOverSeconds;

	private bool burying;

	private float currentChargeTime;

	private bool wasLoopAudioPlayingWhenPaused;

	private float pitchStart;

	private float pitchEnd;

	private bool completed;

	private bool charging;

	private float volumeWhenExit;

	public void Set(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FB21F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		ChargeUpdate();
		MoveUpdate();
		DrawLaser();
	}

	private void DrawLaser()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FBA3C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Surface()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22FB4FA) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Bury()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22FBC28) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void MoveUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FB8CC) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void Despawn()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FBD32) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22FBEB3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22FBFE3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FC0DF) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type BossPylon)}) and cannot be created as IL.");
	}

	private void Reset()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FB421) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.CanvasGroup, actually {'this' (function parameter, type BossPylon)}) and cannot be created as IL.");
	}

	private void FindChargeTime()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FC1F5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void ChargeUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FB697) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnPause(bool paused)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FC697) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Complete()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22FC396) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void ScorePopup()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FC764) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void OnTriggerEnter()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22FC7A8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnTriggerExit()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FC868) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public BossPylon()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22FC8C0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
