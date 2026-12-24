using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class DeathPP : MonoBehaviour
{
	public PostProcessVolume volume;

	private ColorGrading cg;

	private Vignette vignette;

	private bool isEnabled;

	private float deadVignetteIntensity;

	private float deadVignetteSmoothness;

	private float deadContrast;

	private float deadSaturation;

	private bool dead;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2378207) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Rendering.PostProcessing.PostProcessVolume, actually {'this' (function parameter, type DeathPP)}) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23783A3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnPlayerDied()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2378421) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2378488) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public DeathPP()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23786D0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
