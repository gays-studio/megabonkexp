using Cpp2IlInjected;
using UnityEngine;

public class RandomSfx : MonoBehaviour
{
	public AudioClip[] sounds;

	[Range(0f, 3f)]
	public float maxPitch;

	[Range(0f, 3f)]
	public float minPitch;

	public float randomVolume;

	public AudioSource s;

	public bool playOnAwake;

	private float defaultVolume;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21816FD) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Init()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2181793) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void Play(float delay = 0f, float volumeMultiplier = 1f)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217CE4F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Stop()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2181818) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnValidate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2181882) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public RandomSfx()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21818CE) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
