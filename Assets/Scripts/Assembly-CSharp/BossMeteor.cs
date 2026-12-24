using Cpp2IlInjected;
using UnityEngine;

public class BossMeteor : MonoBehaviour
{
	public Transform destination;

	public float speed;

	public GameObject explosionFx;

	public FianlBossCinematic cinematic;

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D0CFB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public BossMeteor()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22D1020) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
