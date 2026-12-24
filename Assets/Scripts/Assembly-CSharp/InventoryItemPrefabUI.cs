using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryItemPrefabUI : MonoBehaviour
{
	public RawImage icon;

	public TextMeshProUGUI t_level;

	public GameObject lockedOverlay;

	public ToolTipObject toolTipObject;

	private UnlockableBase item;

	public GameObject banishedIcon;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x237FF81) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23800A1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnWeaponToggled(WeaponBase weaponBase)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238018D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetBanished()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238039B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetItem(UnlockableBase item)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x236D321) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type InventoryItemPrefabUI)}) and cannot be created as IL.");
	}

	private void RefreshEnabled(bool isEnabled)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2380260) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetItem(EItem eItem)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237B78F) is corrupt (Mismatched instance parameter. Expecting an instance of DataManager, actually {'this' (function parameter, type InventoryItemPrefabUI)}) and cannot be created as IL.");
	}

	private int GetLevel(UnlockableBase item)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238045A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetUnavailable()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23805A0) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type InventoryItemPrefabUI)}) and cannot be created as IL.");
	}
}
