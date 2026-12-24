using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using UnityEngine;

public class InteractableCageKey : BaseInteractable
{
	public GameObject fx;

	private bool done;

	public EItem eItem;

	public override bool Interact()
	{
		if (done)
		{
			return false;
		}
		done = true;
		MyPlayer.Instance.inventory.itemInventory.AddItem(eItem);
		fx.transform.SetParent(null);
		fx.SetActive(value: true);
		UnityEngine.Object.Destroy(base.gameObject);
		return true;
	}

	public override string GetInteractString()
	{
		return DataManager.Instance.GetItem(eItem).GetName();
	}
}
