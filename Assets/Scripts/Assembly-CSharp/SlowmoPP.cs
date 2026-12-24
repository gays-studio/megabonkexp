using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class SlowmoPP : MonoBehaviour
{
	public PostProcessVolume volume;

	private ColorGrading cg;

	private LensDistortion lens;

	private bool isCgEnabled;

	private bool isTimeFreeze;

	private bool isSlowmo;

	private bool isDone;

	private float timer;

	private float transitionTime;

	private float dLens;

	private float dExposure;

	private float dSaturation;

	private float fromLens;

	private float fromExposure;

	private float fromSaturation;

	private Color desiredColor;

	private Color fromColor;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23797F3) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Rendering.PostProcessing.PostProcessVolume, actually {'this' (function parameter, type SlowmoPP)}) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2379BCD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void RefreshTimeFreeze()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2379E51) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnStatusEffectAdded(EStatusEffect eStatusEffect, bool newEffect)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x237A0F3) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnStatusEffectRemoved(EStatusEffect eStatusEffect)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x237A103) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void StartTimeFreeze()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2379F74) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void EndTimeFreeze()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x237A060) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237A194) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public SlowmoPP()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x237A2E0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
