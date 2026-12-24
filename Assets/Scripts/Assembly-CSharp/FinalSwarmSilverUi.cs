using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FinalSwarmSilverUi : MonoBehaviour
{
	public Transform coin;

	public TextMeshProUGUI t_silverMultiplier;

	public TextMeshProUGUI t_difficulty;

	public RawImage progressBar;

	public Image outlineGlow;

	private Material outlineGlowMat;

	private string modifierName;

	public GameObject contentParent;

	private float maxTime;

	private float maxMultiplier;

	private float lastMultiplier;

	private float nextCheckTime;

	private float checkInterval;

	public Gradient colorGradient;

	public float testTime;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2368F59) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23692BC) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void RemoveSilverMultiplier()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2369145) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnFinalSwarmStarted()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x236948B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnFinalSwarmStopped()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2369508) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2369533) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void UpdateMultiplier()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x236996B) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
	}

	private Color GetColor(float lerpValue)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2369E48) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private float GetSwarmTime()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2369E7B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private float GetTimerLerp()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2369D11) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private string GetDifficultyText(float lerpValue)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2369E32) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void OnPlayerInventoryInitialized(PlayerInventory pInv)
	{
		RemoveSilverMultiplier();
	}

	public FinalSwarmSilverUi()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2369F25) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
