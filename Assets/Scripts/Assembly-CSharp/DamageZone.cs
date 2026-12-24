using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Cpp2IlInjected;
using UnityEngine;

public class DamageZone : MonoBehaviour
{
	private WeaponBase weaponBase;

	public float cooldown;

	public TrailRenderer trailRenderer;

	public float defaultRadius;

	private float radius;

	private float nextCheckDamageTime;

	public void Set(WeaponBase weaponBase)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22C6B44) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void UpdateSize()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C6BB3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C6D6F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDrawGizmosSelected()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C7146) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public DamageZone()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C7170) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
