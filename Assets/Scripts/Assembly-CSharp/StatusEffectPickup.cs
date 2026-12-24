using System;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Utility;
using UnityEngine;

public class StatusEffectPickup : MonoBehaviour
{
	public EPickup ePickup;

	public EStatusEffect statusEffect;

	public GameObject sparksEffect;

	public GameObject pickupImpactEffect;

	public bool rotateToPlayerVelocity;

	public bool useFeetPosition = true;

	private float timeLeft;

	public void Set()
	{
		if (HasStatusEffect())
		{
			pickupImpactEffect.transform.SetParent(null);
			DestroySelf();
			return;
		}
		if (GameManager.Instance.GetPlayer() != null)
		{
			base.transform.position = (useFeetPosition ? GameManager.Instance.GetPlayerMovement().GetRbFeetPosition() : GameManager.Instance.GetPlayerMovement().transform.position);
			base.transform.SetParent(GameManager.Instance.GetPlayer().transform);
			if (sparksEffect != null)
			{
				sparksEffect.transform.SetParent(GameManager.Instance.GetPlayer().transform);
				sparksEffect.transform.localPosition = Vector3.zero;
			}
			if (pickupImpactEffect != null)
			{
				pickupImpactEffect.transform.position = GameManager.Instance.GetPlayer().transform.position;
			}
		}
		Pickup.A_PickupTriggered = (Action<Pickup>)Delegate.Combine(Pickup.A_PickupTriggered, new Action<Pickup>(OnPickupTriggered));
		timeLeft = PowerupConstants.GetTime(statusEffect);
	}

	private void OnPickupTriggered(Pickup pickup)
	{
		if (pickup.ePickup == ePickup)
		{
			timeLeft = PowerupConstants.GetTime(statusEffect);
		}
	}

	private void Update()
	{
		timeLeft -= MyTime.deltaTime;
		if (timeLeft <= 0f)
		{
			DestroySelf();
		}
		else if (!(GameManager.Instance.GetPlayer() == null) && rotateToPlayerVelocity)
		{
			Vector3 vector = VectorExtensions.XZVector(GameManager.Instance.GetPlayerMovement().GetVelocity());
			if (vector != Vector3.zero)
			{
				base.transform.rotation = Quaternion.LookRotation(vector);
			}
		}
	}

	private bool HasStatusEffect()
	{
		if (GameManager.Instance == null)
		{
			return true;
		}
		if (GameManager.Instance.GetPlayerInventory().statusEffects.HasStatusEffect(statusEffect) && GameManager.Instance.GetPlayerInventory().statusEffects.statusEffects[statusEffect].addedTime >= MyTime.time)
		{
			return false;
		}
		return GameManager.Instance.GetPlayerInventory().statusEffects.HasStatusEffect(statusEffect);
	}

	private void DestroySelf()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void OnDestroy()
	{
		Pickup.A_PickupTriggered = (Action<Pickup>)Delegate.Remove(Pickup.A_PickupTriggered, new Action<Pickup>(OnPickupTriggered));
		if (sparksEffect != null)
		{
			UnityEngine.Object.Destroy(sparksEffect);
		}
	}
}
