using Cpp2IlInjected;
using UnityEngine;

public class AudioPauser : MonoBehaviour
{
	public AudioSource audioSource;

	private void OnValidate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217D472) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FindAudioSource()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217D502) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217D5CB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x217D753) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnPause(bool isPaused)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217D859) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
