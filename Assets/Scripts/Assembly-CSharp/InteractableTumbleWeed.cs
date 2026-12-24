using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Cpp2IlInjected;
using UnityEngine;

public class InteractableTumbleWeed : BaseInteractable
{
	public const int maxTumbleWeeds = 25;

	private bool broken;

	public Rigidbody rb;

	private Vector3 desiredVelocity;

	private float speed;

	private float actualSpeed;

	private Vector3 lastPos;

	public AudioSource audio;

	private float defaultVolume;

	private float startTime;

	private float stopTime;

	private float scaleMultiplier;

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230D31D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Despawn()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230D6D8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnEnable()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x230D9C0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void SpawnXp(EPickup ePickup, int value, float pickupDelay)
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x230D57D) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230E190) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void Spawn()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230DA24) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FindNewDir()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230E1AA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230E31A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InteractableTumbleWeed()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x230E6FE) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
