using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Audio;

public class LowpassController : MonoBehaviour
{
	public AudioLowPassFilter filter;

	private float defaultCutoff;

	private float desiredCutoff;

	private float lowCutoff;

	private bool isTimeFreeze;

	private bool isUnderwater;

	public AudioMixer audioMixer;

	private float lowpassFrequency;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x217E107) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x217E6BB) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnWaterFilterEnter(Water filter)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x217EBC0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnWaterFilterExit(Water filter)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x217EBD0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnLavaEnter()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x217EBE0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnLavaExit()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x217EBF0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnStatusEffectAdded(EStatusEffect eStatusEffect, bool newEffect)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x217EC03) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnStatusEffectRemoved(EStatusEffect eStatusEffect)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x217ED93) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void RefreshTimeFreeze()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217EC35) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private float GetDesiredCutoff()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x217EDD3) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217EEEB) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.AudioLowPassFilter, actually {'this' (function parameter, type LowpassController)}) and cannot be created as IL.");
	}

	public LowpassController()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x217EFBE) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
