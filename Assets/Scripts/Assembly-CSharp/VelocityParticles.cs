using Cpp2IlInjected;
using UnityEngine;

public class VelocityParticles : MonoBehaviour
{
	public ParticleSystem[] particleSystems;

	private ParticleSystem.VelocityOverLifetimeModule[] velocityModules;

	private Vector3 velocity;

	private Vector3 previousPos;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235619D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2356286) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
