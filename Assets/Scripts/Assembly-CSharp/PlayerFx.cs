using System;
using Assets.Scripts.Managers;
using MilkShake;
using UnityEngine;

public class PlayerFx : MonoBehaviour
{
	public GameObject jumpFx;

	public GameObject landFx;

	public PlayerMovement playerMovement;

	public ShakePreset landingShake;

	private void Awake()
	{
		PlayerMovement.A_Landed = (Action<float>)Delegate.Combine(PlayerMovement.A_Landed, new Action<float>(OnLanded));
		PlayerMovement.A_Jumped = (Action<PlayerMovement>)Delegate.Combine(PlayerMovement.A_Jumped, new Action<PlayerMovement>(OnJumped));
	}

	private void OnDestroy()
	{
		PlayerMovement.A_Landed = (Action<float>)Delegate.Remove(PlayerMovement.A_Landed, new Action<float>(OnLanded));
		PlayerMovement.A_Jumped = (Action<PlayerMovement>)Delegate.Remove(PlayerMovement.A_Jumped, new Action<PlayerMovement>(OnJumped));
	}

	private void OnJumped(PlayerMovement obj)
	{
		ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = ParticleSpawner.SpawnParticles(jumpFx, playerMovement.feet.position, jumpFx.transform.rotation).GetComponent<ParticleSystem>().velocityOverLifetime;
		velocityOverLifetime.x = playerMovement.GetRb().velocity.x * 0.5f;
		velocityOverLifetime.z = playerMovement.GetRb().velocity.z * 0.5f;
	}

	private void OnLanded(float fallSpeed)
	{
		if (!(fallSpeed < 8f))
		{
			ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = ParticleSpawner.SpawnParticles(landFx, playerMovement.feet.position, Quaternion.LookRotation(Vector3.up)).GetComponent<ParticleSystem>().velocityOverLifetime;
			velocityOverLifetime.x = playerMovement.GetRb().velocity.x * 1.4f;
			velocityOverLifetime.z = playerMovement.GetRb().velocity.z * 1.4f;
			PlayerCamera.Instance.shaker.Shake(landingShake);
		}
	}
}
