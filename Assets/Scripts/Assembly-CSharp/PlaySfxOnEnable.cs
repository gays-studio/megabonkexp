using Cpp2IlInjected;
using UnityEngine;

public class PlaySfxOnEnable : MonoBehaviour
{
	public RandomSfx randomSfx;

	public AudioSource audioSource;

	private void OnEnable()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2181616) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnValidate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2181699) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
