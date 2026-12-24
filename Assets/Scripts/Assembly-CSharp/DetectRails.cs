using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups;
using UnityEngine;

public class DetectRails : MonoBehaviour
{
	public LayerMask whatIsRails;

	private PlayerMovement playerMovement;

	private Collider[] buffer = new Collider[10];

	private string railTag = "Rail";

	private void Awake()
	{
		playerMovement = GetComponent<PlayerMovement>();
		PlayerHealth.A_TakeDamage = (Action<PlayerHealth, DamageContainer, bool>)Delegate.Combine(PlayerHealth.A_TakeDamage, new Action<PlayerHealth, DamageContainer, bool>(OnDamage));
	}

	private void OnDestroy()
	{
		PlayerHealth.A_TakeDamage = (Action<PlayerHealth, DamageContainer, bool>)Delegate.Remove(PlayerHealth.A_TakeDamage, new Action<PlayerHealth, DamageContainer, bool>(OnDamage));
	}

	private void OnDamage(PlayerHealth arg1, DamageContainer arg2, bool arg3)
	{
		playerMovement.StopRail();
	}

	private void FixedUpdate()
	{
		if (playerMovement == null || playerMovement.GetRb() == null || playerMovement.IsGrinding() || !playerMovement.CanStartGrind())
		{
			return;
		}
		float num = playerMovement.playerRadius * 1.75f;
		Vector3 position = playerMovement.GetRbFeetPosition() + Vector3.up * (0.5f * num);
		int num2 = Physics.OverlapSphereNonAlloc(position, num, buffer, whatIsRails);
		for (int i = 0; i < num2; i++)
		{
			Collider collider = buffer[i];
			if (collider.CompareTag(railTag))
			{
				Rail component = collider.GetComponent<Rail>();
				if (!(component == null) && !component.IsOnCooldown())
				{
					playerMovement.StartRail(component);
					break;
				}
			}
		}
	}
}
