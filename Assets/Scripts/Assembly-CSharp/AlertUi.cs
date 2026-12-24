using Assets.Scripts.Game.Spawning;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class AlertUi : MonoBehaviour
{
	public TextMeshProUGUI t_alert;

	public AudioSource audio;

	public AudioClip c_swarm;

	public AudioClip c_finalSwarm;

	public AudioClip c_boss;

	public Color swarmColor;

	public Color swarmFinalColor;

	public Color bossColor;

	private float timer;

	private bool startedFade;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2366B74) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2366D84) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnSwarmStarted()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2366F15) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void OnFinalSwarmStarted()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2367085) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void OnNewWave(EWaveType waveType)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2367098) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetAlertBoss()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23670E6) is corrupt (Mismatched instance parameter. Expecting an instance of TMPro.TMP_Text, actually {'this' (function parameter, type AlertUi)}) and cannot be created as IL.");
	}

	public void SetAlertTimesUp()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23672B6) is corrupt (Mismatched instance parameter. Expecting an instance of TMPro.TMP_Text, actually {'this' (function parameter, type AlertUi)}) and cannot be created as IL.");
	}

	public void SetAlert(EWaveType waveType)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2366F5F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void AnimateAlert()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2367185) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x236737A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void StartFade()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2367680) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Disable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23676D8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
