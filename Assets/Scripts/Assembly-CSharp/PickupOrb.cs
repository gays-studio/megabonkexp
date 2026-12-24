using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Cpp2IlInjected;
using UnityEngine;

public class PickupOrb : MonoBehaviour
{
	public GameObject hitEffect;

	public TrailRenderer trail;

	public ParticleSystem[] particleSystems;

	public Rigidbody rb;

	public EPickup ePickup;

	private float timeoutAtTime;

	private bool isDone;

	private void Awake()
	{
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23166D1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Set(EPickup ePickup)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x231685B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnCollisionEnter(Collision collision)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2316B17) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Timeout()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2316767) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
