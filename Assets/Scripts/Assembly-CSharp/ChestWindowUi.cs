using System;
using System.Collections;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class ChestWindowUi : BaseEncounterWindow
{
	public TextMeshProUGUI t_itemName;

	public TextMeshProUGUI t_itemDesc;

	public TextMeshProUGUI t_itemRarity;

	public ChestOpening chestOpening;

	public LevelupScreen levelupScreen;

	public MyButtonOffersUtility b_banish;

	public MyButton b_open;

	public MyButton b_leave;

	public MyButton b_take;

	public ItemData itemData;

	public Window window;

	public static Action A_Open;

	public static Action A_Close;

	private EChest chestType;

	private void Awake()
	{
		ChestOpening.A_ChestFinished = (Action<ItemData>)Delegate.Combine(ChestOpening.A_ChestFinished, new Action<ItemData>(OpeningFinished));
	}

	private void OnDestroy()
	{
		ChestOpening.A_ChestFinished = (Action<ItemData>)Delegate.Remove(ChestOpening.A_ChestFinished, new Action<ItemData>(OpeningFinished));
	}

	public override void Open(EEncounter encounterType)
	{
		chestOpening.gameObject.SetActive(value: true);
		base.gameObject.SetActive(value: true);
		chestType = ChestUtility.EncounterToChestType(encounterType);
		chestOpening.SetChest(chestType);
		b_take.gameObject.SetActive(value: false);
		b_leave.gameObject.SetActive(value: false);
		b_open.gameObject.SetActive(value: false);
		b_banish.gameObject.SetActive(value: false);
		t_itemName.CrossFadeAlpha(0f, 0f, ignoreTimeScale: true);
		t_itemDesc.CrossFadeAlpha(0f, 0f, ignoreTimeScale: true);
		t_itemRarity.CrossFadeAlpha(0f, 0f, ignoreTimeScale: true);
		ControllerShaker.Shake(0, 0.4f, 0.35f);
		Invoke("ShowOpenButton", 0.35f);
		A_Open?.Invoke();
	}

	private void ShowOpenButton()
	{
		b_open.gameObject.SetActive(value: true);
	}

	public override void OnClose()
	{
		base.gameObject.SetActive(value: false);
		MyInputManager.RefreshHorizontalNavigationForChests(false);
		A_Close?.Invoke();
	}

	public override void ChooseOffer(int index)
	{
	}

	private void OpeningFinished(ItemData unused)
	{
		b_take.gameObject.SetActive(value: true);
		b_banish.gameObject.SetActive(value: true);
		b_banish.SetAmount(levelupScreen.GetBanishes(), levelupScreen.GetShopToolPrice(levelupScreen.GetBanishesUsed()));
		ButtonManager.ForceHoverButton(b_take.GetComponent<MyButton>());
		ControllerShaker.StopShakes();
		ControllerShaker.Shake(0, 0.7f, 0.25f);
		StartCoroutine(AnimateText());
	}

	private IEnumerator AnimateText()
	{
		t_itemName.text = itemData.GetName();
		t_itemDesc.text = itemData.GetDescription();
		t_itemRarity.text = LocalizationUtility.GetRarity(itemData.rarity);
		t_itemRarity.color = MyColorUtility.GetItemRarityColor(itemData.rarity);
		StartCoroutine(AnimateSingleTextObject(t_itemRarity, 0.35f));
		StartCoroutine(AnimateSingleTextObject(t_itemName, 0.35f));
		yield return new WaitForSeconds(0.25f);
		yield return StartCoroutine(AnimateSingleTextObject(t_itemDesc, 0.35f));
	}

	private IEnumerator AnimateSingleTextObject(TextMeshProUGUI text, float fadeTime)
	{
		yield return null;
		text.CrossFadeAlpha(1f, fadeTime, ignoreTimeScale: true);
		float timer = 0f;
		while (timer < fadeTime)
		{
			timer += Time.deltaTime;
			float x = Mathf.Clamp01(timer / fadeTime);
			text.transform.localScale = Vector3.Lerp(Vector3.one * 1.25f, Vector3.one, Easing.InCirc(x));
			yield return null;
		}
		text.transform.localScale = Vector3.one;
	}

	public void OpenButton()
	{
		itemData = ItemUtility.GetRandomChestItem(chestType, PlayerStats.GetStat(EStat.Luck));
		chestOpening.OpenChest(itemData);
		b_open.gameObject.SetActive(value: false);
		ButtonManager.SetNull();
		SelectionArrow.Instance.Hide();
		MyInputManager.RefreshHorizontalNavigationForChests(true);
	}

	public void TakeButton()
	{
		MyPlayer.Instance.inventory.itemInventory.AddItem(itemData.eItem);
		UiManager.Instance.encounterWindows.RewardFinished();
	}

	public void DiscardButton()
	{
		UnityEngine.Object.Instantiate(EffectManager.Instance.chestDiscard, MyPlayer.Instance.transform.position + MyPlayer.Instance.transform.up * 1.5f, Quaternion.identity);
		UiManager.Instance.encounterWindows.RewardFinished();
	}

	public void BanishButton()
	{
		if (levelupScreen.GetBanishes() <= 0 || MyPlayer.Instance.inventory.gold < (float)levelupScreen.GetShopToolPrice(levelupScreen.GetBanishesUsed()))
		{
			AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "NO_BANISHES"), b_banish.transform.position, Color.white);
			return;
		}
		MyPlayer.Instance.inventory.ChangeGold(-levelupScreen.GetShopToolPrice(levelupScreen.GetBanishesUsed()));
		RunUnlockables.BanishItem(itemData);
		levelupScreen.DecrementBanishes();
		UiManager.Instance.encounterWindows.RewardFinished();
		EffectManager.Instance.BanishItem(itemData);
	}
}
