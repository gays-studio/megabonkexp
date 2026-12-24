using Cpp2IlInjected;
using UnityEngine;

public class SlideEffect : MonoBehaviour
{
	public PlayerMovement playerMovement;

	public GameObject parent;

	public GameObject dirtParticles;

	private float minSpeed;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2355C43) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2355C8A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public SlideEffect()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2356160) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
