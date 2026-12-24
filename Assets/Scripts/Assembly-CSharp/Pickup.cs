using System;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Cpp2IlInjected;
using UnityEngine;

public class Pickup : MonoBehaviour
{
	public LinkedListNode<Pickup> linkedListNode;

	public EPickup ePickup;

	private int value;

	private bool pickedUp;

	private Transform target;

	private float speed;

	public Collider collider;

	public Action<int> A_ValueUpdated;

	public static Action<Pickup> A_PickupTriggered;

	private Vector3 startPosition;

	private float readyForPickupTime;

	private bool ignoreMagnetMultiplier;

	public float floatOffset;

	public float floatSpeed;

	private float floatRandomOffset;

	public float floatRotationSpeed;

	public bool animateRotation;

	public bool animatePosition;

	private void OnEnable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23141DB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Set(Vector3 pos, int value, float pickupDelay)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23142B2) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2314361) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void AddValue(int addValue)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x231437D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void AddValue(Pickup other)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2314394) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetValue(int v)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x231425A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnTriggerStay(Collider other)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x231441D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void StartFollowingPlayer(Transform target)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x230E032) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void ApplyPickup()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23145CB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void ShowUi(EPickup ePickup)
	{
		throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x23147AF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23149CC) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2314E2C) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public virtual bool CanPickup()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2314F24) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public int GetValue()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2314F83) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public Pickup()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2314F90) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
