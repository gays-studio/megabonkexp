using Assets.Scripts.Inventory__Items__Pickups.Items;
using Cpp2IlInjected;
using UnityEngine;

public class HealingZone : MonoBehaviour
{
	private float healInterval;

	private float nextHealTime;

	private float radius;

	private float healPerInterval;

	private float defaultHealingPerInterval;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22CE179) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22CE379) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22CE552) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22CEAC4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnItemChanged(EItem item)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22CEC23) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnItemChanged(EItem arg1, bool arg2)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22CEC33) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void RefreshStats()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22CE815) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private float GetRadius()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22CEC45) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	private float GetHealAmount()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22CEC55) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public HealingZone()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22CEC60) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
