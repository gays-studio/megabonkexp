using Cpp2IlInjected;
using UnityEngine;

public class RobinetteAudio : MonoBehaviour
{
	public AudioSource audioSource;

	public float desiredVolume;

	public Animator animator;

	private void Awake()
	{
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2181925) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public RobinetteAudio()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2181B30) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
