using UnityEngine;

public class VelocityParticles : MonoBehaviour
{
	public ParticleSystem[] particleSystems;

	private ParticleSystem.VelocityOverLifetimeModule[] velocityModules;

	private Vector3 velocity;

	private Vector3 previousPos;

	private void Start()
	{
		previousPos = transform.position;
		velocityModules = new ParticleSystem.VelocityOverLifetimeModule[particleSystems.Length];
		for (int i = 0; i < particleSystems.Length; i++)
		{
			velocityModules[i] = particleSystems[i].velocityOverLifetime;
		}
	}

	private void Update()
	{
		Vector3 b = (transform.position - previousPos) / Time.deltaTime;
		velocity = Vector3.Lerp(velocity, b, Time.deltaTime * 20f);
		for (int i = 0; i < velocityModules.Length; i++)
		{
			velocityModules[i].x = velocity.x;
			velocityModules[i].y = velocity.y;
			velocityModules[i].z = velocity.z;
		}
		previousPos = transform.position;
	}
}
