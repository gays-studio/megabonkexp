using Cpp2IlInjected;
using UnityEngine;

public class FootstepFx : MonoBehaviour
{
	public RandomSfx sfx;

	public ParticleSystem ps;

	private bool inited;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2354814) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnEnable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23548AB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
