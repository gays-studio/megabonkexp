using System.Collections.Generic;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Cpp2IlInjected;
using UnityEngine;

public class AuraAttacks : MonoBehaviour
{
	private Dictionary<EWeapon, ConstantAttack> auras;

	public AegisAttack aegisAttack;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2165FEE) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x216637E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnInventoryInitialized(PlayerInventory inventory)
	{
		Refresh();
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21668DE) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2166745) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnWeaponAdded(WeaponBase weaponBase)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2166932) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnWeaponRemoved(WeaponBase weaponBase)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2166C7E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnWeaponToggle(WeaponBase weaponBase)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2166D54) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2166E0D) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public AuraAttacks()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2167159) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
