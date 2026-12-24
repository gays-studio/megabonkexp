using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Utility;
using UnityEngine;

public class AuraAttacks : MonoBehaviour
{
	private Dictionary<EWeapon, ConstantAttack> auras = new Dictionary<EWeapon, ConstantAttack>();

	public AegisAttack aegisAttack;

	private void Awake()
	{
		WeaponInventory.A_WeaponAdded = (Action<WeaponBase>)Delegate.Combine(WeaponInventory.A_WeaponAdded, new Action<WeaponBase>(OnWeaponAdded));
		WeaponInventory.A_WeaponRemoved = (Action<WeaponBase>)Delegate.Combine(WeaponInventory.A_WeaponRemoved, new Action<WeaponBase>(OnWeaponRemoved));
		WeaponInventory.A_WeaponToggled = (Action<WeaponBase>)Delegate.Combine(WeaponInventory.A_WeaponToggled, new Action<WeaponBase>(OnWeaponToggle));
		MyPlayer.A_PlayerInventoryInitialized = (Action<PlayerInventory>)Delegate.Combine(MyPlayer.A_PlayerInventoryInitialized, new Action<PlayerInventory>(OnInventoryInitialized));
	}

	private void OnDestroy()
	{
		WeaponInventory.A_WeaponAdded = (Action<WeaponBase>)Delegate.Remove(WeaponInventory.A_WeaponAdded, new Action<WeaponBase>(OnWeaponAdded));
		WeaponInventory.A_WeaponRemoved = (Action<WeaponBase>)Delegate.Remove(WeaponInventory.A_WeaponRemoved, new Action<WeaponBase>(OnWeaponRemoved));
		WeaponInventory.A_WeaponToggled = (Action<WeaponBase>)Delegate.Remove(WeaponInventory.A_WeaponToggled, new Action<WeaponBase>(OnWeaponToggle));
		MyPlayer.A_PlayerInventoryInitialized = (Action<PlayerInventory>)Delegate.Remove(MyPlayer.A_PlayerInventoryInitialized, new Action<PlayerInventory>(OnInventoryInitialized));
	}

	private void OnInventoryInitialized(PlayerInventory inventory)
	{
		Refresh();
	}

	private void Start()
	{
		Refresh();
		base.transform.SetParent(null);
	}

	private void Refresh()
	{
		if (MyPlayer.Instance == null || MyPlayer.Instance.inventory == null)
		{
			return;
		}
		foreach (WeaponBase value in MyPlayer.Instance.inventory.weaponInventory.weapons.Values)
		{
			OnWeaponAdded(value);
		}
	}

	private void OnWeaponAdded(WeaponBase weaponBase)
	{
		if (MyPlayer.Instance.inventory == null || !weaponBase.weaponData.isAura || auras.ContainsKey(weaponBase.weaponData.eWeapon))
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(weaponBase.weaponData.attack);
		gameObject.transform.SetParent(MyPlayer.Instance.feet);
		gameObject.transform.localPosition = Vector3.zero + Vector3.up * 0.01f;
		ConstantAttack component = gameObject.GetComponent<ConstantAttack>();
		auras.Add(weaponBase.weaponData.eWeapon, component);
		component.Set(weaponBase);
		if (weaponBase.weaponData.eWeapon == EWeapon.Aegis)
		{
			aegisAttack = gameObject.GetComponent<AegisAttack>();
		}
	}

	private void OnWeaponRemoved(WeaponBase weaponBase)
	{
		if (auras.ContainsKey(weaponBase.weaponData.eWeapon))
		{
			UnityEngine.Object.Destroy(auras[weaponBase.weaponData.eWeapon].gameObject);
			auras.Remove(weaponBase.weaponData.eWeapon);
		}
	}

	private void OnWeaponToggle(WeaponBase weaponBase)
	{
		if (weaponBase.enabled)
		{
			OnWeaponAdded(weaponBase);
		}
		else
		{
			OnWeaponRemoved(weaponBase);
		}
	}

	private void Update()
	{
		foreach (ConstantAttack value in auras.Values)
		{
			if (!value.IsManualRotation())
			{
				Vector3 up = MyPlayer.Instance.playerRenderer.transform.up;
				value.transform.up = up;
				value.transform.Rotate(up, MyTime.time * 20f * value.GetAuraRotationSpeed(), Space.World);
			}
		}
	}
}
