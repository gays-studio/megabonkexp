using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UI;
using Utility;

public class InteractableMicrowave : BaseInteractable
{
	public Material matCommon;

	public Material matRare;

	public Material matEpic;

	public Material matLegendary;

	public Renderer meshRenderer;

	public static InteractableMicrowave currentlyInteracting;

	public Animator animator;

	public AudioSource sfxStart;

	public AudioSource sfxFinish;

	public GameObject particles;

	public GameObject explosion;

	public RawImage itemIcon;

	public Transform microwaveCenterTransform;

	public GameObject exclamationMark;

	public GameObject progressBar;

	public GameObject minimapIcon;

	public GameObject cookingParticles;

	public RawImage progressBarProgress;

	public static Action<EItem> A_Used;

	public static Action A_Exploded;

	private float readyAtTime;

	private bool hasItem;

	private EItem newItem;

	public static string debugName = "Microwaves";

	public EItemRarity rarity { get; private set; }

	public int usesLeft { get; private set; }

	public bool isCooking { get; private set; }

	private new void Start()
	{
		base.Start();
		rarity = Rarity.GetShadyGuyRarity(0f, new float[4] { 0.75f, 0.15f, 0.075f, 0.025f });
		switch (rarity)
		{
		case EItemRarity.Common:
			meshRenderer.material = matCommon;
			break;
		case EItemRarity.Rare:
			meshRenderer.material = matRare;
			break;
		case EItemRarity.Epic:
			meshRenderer.material = matEpic;
			break;
		case EItemRarity.Legendary:
			meshRenderer.material = matLegendary;
			break;
		}
		usesLeft = GetUses(rarity);
	}

	public override bool Interact()
	{
		if (isCooking)
		{
			return false;
		}
		if (hasItem)
		{
			hasItem = false;
			readyAtTime = MyTime.time + 0.5f;
			MyPlayer.Instance.inventory.itemInventory.AddItem(newItem);
			animator.Play("Idle");
			particles.SetActive(value: false);
			if (usesLeft <= 0)
			{
				Invoke("Explode", 0.5f);
			}
			return true;
		}
		if (MyPlayer.Instance.inventory.gold < (float)GetPrice())
		{
			AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "CANT_AFFORD"), new Vector3((float)Screen.width * 0.55f, (float)Screen.height * 0.55f, 0f), MyColorUtility.interactDisabledOutlineColor, 0.75f);
			return false;
		}
		if (MyPlayer.Instance.inventory.itemInventory.GetUniqueItemsInRarity(rarity) <= 1)
		{
			Dictionary<string, string> smartStrings = new Dictionary<string, string> { { "rarity", LocalizationUtility.GetRarity(rarity) } };
			string localizedString = LocalizationUtility.GetLocalizedString("PopupText", "MICROWAVE_NEED_RARITY", smartStrings);
			AlwaysUi.Instance.UiTextPopup.SetText(localizedString, new Vector3((float)Screen.width * 0.55f, (float)Screen.height * 0.55f, 0f), MyColorUtility.interactDisabledOutlineColor, 0.75f);
			return false;
		}
		currentlyInteracting = this;
		UiManager.Instance.encounterWindows.AddEncounter(EEncounter.Microwave);
		return false;
	}

	public void UseMicrowave(EItem eItemToCreate)
	{
		StartCoroutine(CookItem(eItemToCreate));
		A_Used?.Invoke(eItemToCreate);
	}

	private IEnumerator CookItem(EItem itemToCreate)
	{
		usesLeft--;
		List<EItem> list = new List<EItem>();
		foreach (EItem key in MyPlayer.Instance.inventory.itemInventory.items.Keys)
		{
			if (DataManager.Instance.GetItem(key).rarity == rarity && key != itemToCreate)
			{
				list.Add(key);
			}
		}
		EItem eItem = list[MyRandom.random.Next(0, list.Count)];
		MyPlayer.Instance.inventory.itemInventory.RemoveItem(eItem, showEffect: false);
		EffectManager.Instance.TakeItem(DataManager.Instance.GetItem(eItem), microwaveCenterTransform, Vector3.zero, 0.85f, 0.15f);
		MyPlayer.Instance.inventory.ChangeGold(-GetPrice());
		isCooking = true;
		sfxStart.Play();
		animator.Play("Start");
		exclamationMark.SetActive(value: false);
		cookingParticles.SetActive(value: true);
		progressBar.SetActive(value: true);
		float timer = 0f;
		float cookTime = GetCookTime();
		while (timer < cookTime)
		{
			timer += MyTime.deltaTime;
			progressBarProgress.transform.localScale = new Vector3(timer / cookTime, 1f, 1f);
			yield return null;
		}
		isCooking = false;
		hasItem = true;
		newItem = itemToCreate;
		sfxFinish.Play();
		sfxStart.Stop();
		animator.Play("Finish");
		itemIcon.texture = DataManager.Instance.GetItem(newItem).icon;
		particles.SetActive(value: true);
		exclamationMark.SetActive(value: true);
		cookingParticles.SetActive(value: false);
		progressBar.SetActive(value: false);
	}

	private float GetCookTime()
	{
		return 4f + (float)rarity * 2f;
	}

	private void Explode()
	{
		exclamationMark.SetActive(value: false);
		explosion.SetActive(value: true);
		animator.Play("Explode");
		minimapIcon.SetActive(value: false);
		A_Exploded?.Invoke();
	}

	public override bool CanInteract()
	{
		if (hasItem)
		{
			return true;
		}
		if (usesLeft <= 0)
		{
			return false;
		}
		if (isCooking)
		{
			return false;
		}
		return MyTime.time > readyAtTime;
	}

	public override string GetInteractString()
	{
		if (hasItem)
		{
			Dictionary<string, string> smartStrings = new Dictionary<string, string> { { "item", EnumUtility.EnumToReadable(newItem.ToString()) } };
			return LocalizationUtility.GetLocalizedString("Game_Interactables", "MICROWAVE_TAKE", smartStrings);
		}
		return LocalizationUtility.GetLocalizedString("Game_Interactables", "MICROWAVE_USE") + $" | <sprite name=gold>{GetPrice()}";
	}

	public int GetPrice()
	{
		return Mathf.RoundToInt((float)MoneyUtility.GetChestPrice() * 0.34f);
	}

	private int GetUses(EItemRarity itemRarity)
	{
		return itemRarity switch
		{
			EItemRarity.Common => 3,
			EItemRarity.Rare => 2,
			EItemRarity.Epic => 2,
			EItemRarity.Legendary => 1,
			_ => 3,
		};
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
