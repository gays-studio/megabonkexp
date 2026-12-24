using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine;

public class StatusEffectPickup : MonoBehaviour
{
	public EPickup ePickup;

	public EStatusEffect statusEffect;

	public GameObject sparksEffect;

	public GameObject pickupImpactEffect;

	public bool rotateToPlayerVelocity;

	public bool useFeetPosition;

	private float timeLeft;

	public void Set()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23174BD) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnPickupTriggered(Pickup pickup)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2317B04) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2317BD8) is corrupt (Mismatched instance parameter. Expecting an instance of GameManager, actually {'this' (function parameter, type StatusEffectPickup)}) and cannot be created as IL.");
	}

	private bool HasStatusEffect()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x231794F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void DestroySelf()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2317AC5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2317DEE) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public StatusEffectPickup()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2317EF0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
