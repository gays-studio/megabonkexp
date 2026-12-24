using Cpp2IlInjected;
using UnityEngine;

public class PauseAudio : MonoBehaviour
{
	public AudioSource source;

	private bool isPaused;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2181313) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2181443) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnValidate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x218152D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnPause(bool paused)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218155D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
