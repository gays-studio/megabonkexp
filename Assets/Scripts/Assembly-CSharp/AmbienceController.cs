using Cpp2IlInjected;
using UnityEngine;

public class AmbienceController : MonoBehaviour
{
	public AudioClip dungeonAmbience;

	public AudioSource audioSource;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217C126) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x217C35D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x217C4CD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDungeonStarted()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217C2CB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDungeonEnded()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217C62E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
