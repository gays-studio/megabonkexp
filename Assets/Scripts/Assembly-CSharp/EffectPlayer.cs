using System;
using Cpp2IlInjected;
using UnityEngine;

public class EffectPlayer : MonoBehaviour
{
	public float psMinInterval;

	public ParticleSystem ps;

	public AudioSpamFilter audioSpamFilter;

	public RandomSfx randomSfx;

	private float nextPlayTime;

	public bool playOnEnable;

	public Action A_Played;

	private void OnEnable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2355994) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Play()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2355A3B) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.ParticleSystem, actually {'this' (function parameter, type EffectPlayer)}) and cannot be created as IL.");
	}

	private void OnValidate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2355B5B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public EffectPlayer()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2355C30) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
