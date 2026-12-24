using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class AnimatedMesh : MonoBehaviour
{
	public delegate void AnimationEndEvent(string Name);

	[SerializeField]
	private AnimatedMeshScriptableObject AnimationSO;

	private MeshFilter Filter;

	[Header("Debug")]
	[SerializeField]
	private int Tick;

	[SerializeField]
	private int AnimationIndex;

	[SerializeField]
	private string AnimationName;

	private List<Mesh> AnimationMeshes;

	public bool paused;

	[CompilerGenerated]
	private AnimationEndEvent m_OnAnimationEnd;

	private float LastTickTime;

	private float tickInterval;

	public bool testing;

	public event AnimationEndEvent OnAnimationEnd
	{
		[CompilerGenerated]
		add
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2164CDF) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
		[CompilerGenerated]
		remove
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2164D6F) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}

	public void SetAnimation(AnimatedMeshScriptableObject animation)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2164E03) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2164ECD) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void Pause()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2164F00) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void UnPause()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2164F10) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2164F61) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public AnimatedMesh()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2165030) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
