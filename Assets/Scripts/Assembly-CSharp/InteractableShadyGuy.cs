using System;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using UnityEngine;

public class InteractableShadyGuy : BaseInteractable
{
	public Material matRare;

	public Material matEpic;

	public Material matLegendary;

	public SkinnedMeshRenderer meshRenderer;

	public GameObject smokeFx;

	public RandomSfx purchaseSfx;

	public GameObject[] hideAfterPurchase;

	public EItemRarity rarity;

	public List<ItemData> items;

	public List<int> prices;

	public static InteractableShadyGuy currentlyInteracting;

	private float[] pricesMultipliers;

	public static Action<InteractableShadyGuy> A_ShadyGuyDone;

	private bool done;

	public static string debugName = "Shady Guy";

	private new void Start()
	{
		base.Start();
		rarity = Rarity.GetShadyGuyRarity(0f);
		if (rarity == EItemRarity.Legendary)
		{
			meshRenderer.material = matLegendary;
		}
		else if (rarity == EItemRarity.Epic)
		{
			meshRenderer.material = matEpic;
		}
		else if (rarity == EItemRarity.Rare)
		{
			meshRenderer.material = matRare;
		}
		Invoke("FindItems", 1f);
		UpgradePicker.A_ShadyGuyDone = (Action)Delegate.Combine(UpgradePicker.A_ShadyGuyDone, new Action(OnShadyGuyDone));
	}

	private void FindItems()
	{
		items = InventoryUtility.GetRandomItemsShadyGuy(rarity);
		pricesMultipliers = new float[items.Count];
		for (int i = 0; i < items.Count; i++)
		{
			pricesMultipliers[i] = UnityEngine.Random.Range(0.5f, 1.5f);
		}
		UpdatePrices();
	}

	private void UpdatePrices()
	{
		prices = new List<int>();
		for (int i = 0; i < items.Count; i++)
		{
			int itemPriceShadyGuy = MoneyUtility.GetItemPriceShadyGuy(items[i].rarity);
			prices.Add(Mathf.RoundToInt((float)itemPriceShadyGuy * pricesMultipliers[i]));
		}
	}

	private new void OnDestroy()
	{
		base.OnDestroy();
		UpgradePicker.A_ShadyGuyDone = (Action)Delegate.Remove(UpgradePicker.A_ShadyGuyDone, new Action(OnShadyGuyDone));
	}

	public override bool Interact()
	{
		currentlyInteracting = this;
		UpdatePrices();
		UiManager.Instance.encounterWindows.AddEncounter(EEncounter.ShadyGuy);
		return false;
	}

	public override string GetInteractString()
	{
		return LocalizationUtility.GetLocalizedString("Game_Interactables", "SHADY_GUY_INTERACT");
	}

	private void OnShadyGuyDone()
	{
		if (currentlyInteracting == this)
		{
			AudioManager.Instance.purchaseSfx.Play();
			done = true;
			Invoke("Disappear", 1f);
			GameObject[] array = hideAfterPurchase;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: false);
			}
			currentlyInteracting = null;
			A_ShadyGuyDone?.Invoke(this);
		}
	}

	private void Disappear()
	{
		UnityEngine.Object.Destroy(base.gameObject.transform.parent.gameObject);
		smokeFx.transform.SetParent(null);
		smokeFx.GetComponent<AudioSource>().enabled = true;
		smokeFx.SetActive(value: true);
		smokeFx.AddComponent<DestroyObject>().time = 2f;
		EffectManager.Instance.PopupText(LocalizationUtility.GetLocalizedString("Game_Interactables", "SHADY_GUY_LEAVE"), Color.white, hideAfterPurchase[1].transform.position, 22);
	}

	public override bool CanInteract()
	{
		return !done;
	}

	public override bool ShowInDebug()
	{
		return true;
	}

	public override string GetDebugName()
	{
		return debugName;
	}
}
