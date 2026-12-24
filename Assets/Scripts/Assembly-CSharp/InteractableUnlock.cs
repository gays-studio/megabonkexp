using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using UnityEngine;
using UnityEngine.UI;

public class InteractableUnlock : BaseInteractable
{
	public UnlockableBase unlock;

	public GameObject fx;

	public RawImage icon;

	private bool done;

	public bool useUnlock = true;

	private new void Start()
	{
		base.Start();
		icon.texture = unlock.GetIcon();
	}

	public override bool Interact()
	{
		if (done)
		{
			return false;
		}
		done = true;
		if (useUnlock)
		{
			MyAchievements.TryUnlock(unlock.GetUnlockRequirement().internalName);
		}
		if (unlock is WeaponData weaponData)
		{
			MyPlayer.Instance.inventory.weaponInventory.AddWeapon(DataManager.Instance.GetWeapon(weaponData.eWeapon), null);
		}
		else if (unlock is TomeData tomeData)
		{
			MyPlayer.Instance.inventory.tomeInventory.AddTome(tomeData, tomeData.GetUpgradeOffer(ERarity.New), ERarity.New);
		}
		else if (unlock is ItemData itemData)
		{
			MyPlayer.Instance.inventory.itemInventory.AddItem(itemData.eItem);
		}
		else if (unlock is HatData hatData)
		{
			MyPlayer.Instance.playerRenderer.SetHat(hatData);
		}
		fx.transform.SetParent(null);
		fx.SetActive(value: true);
		UnityEngine.Object.Destroy(base.gameObject);
		return true;
	}

	public override string GetInteractString()
	{
		return unlock.GetName();
	}
}
