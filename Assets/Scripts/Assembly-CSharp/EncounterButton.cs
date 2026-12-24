using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EncounterButton : MyButton
{
	public GameObject rarityContainer;

	public Image background;

	public Image selectedOverlay;

	public RawImage iconBorder;

	public RawImage iconBackground;

	public TextMeshProUGUI t_description;

	public TextMeshProUGUI t_rarity;

	public int index;

	private EncounterUi encounterUi;

	private bool canAccept = true;

	private string cantAcceptReason;

	public void Init(EncounterUi encounterUi, int index)
	{
		this.encounterUi = encounterUi;
		this.index = index;
	}

	public void SetOffer(EncounterOffer offer, bool showRarity)
	{
		StopHover();
		rarityContainer.gameObject.SetActive(showRarity);
		if (showRarity)
		{
			t_rarity.text = LocalizationUtility.GetRarity(offer.rarity);
			iconBorder.color = MyColorUtility.RarityToColor(offer.rarity);
			iconBackground.color = MyColorUtility.GetRarityColorBackground(offer.rarity);
			background.color = MyColorUtility.GetRarityColorBackground(offer.rarity);
		}
		else
		{
			rarityContainer.gameObject.SetActive(false);
		}
		t_description.text = offer.GetEffectsDescription();
		canAccept = offer.CanAccept(out cantAcceptReason);
		TimeoutButton(0.5f);
	}

	private void TimeoutButton(float time)
	{
		GetComponent<Button>().interactable = false;
		Invoke("EnableButton", time);
	}

	private void EnableButton()
	{
		GetComponent<Button>().interactable = true;
	}

	public void SetDeclineOffer(int numOffers)
	{
		rarityContainer.gameObject.SetActive(false);
		Color hexToColor = MyColorUtility.GetHexToColor(MyColorUtility.negativeColorString);
		background.color = Color.Lerp(hexToColor, Color.black, 0.8f);
		t_description.text = LocalizationUtility.GetLocalizedString("Game_Ui", "IGNORE_OFFERS") ?? "";
		TimeoutButton(0.5f);
	}

	public override void StartHover()
	{
		isHovering = true;
		selectedOverlay.enabled = true;
	}

	public override void StopHover()
	{
		isHovering = false;
		selectedOverlay.enabled = false;
	}

	protected override void OnClick()
	{
		if (canAccept)
		{
			encounterUi.ChooseOffer(index);
		}
		else
		{
			AlwaysUi.Instance.UiTextPopup.SetText(cantAcceptReason, base.transform.position, new Color(1f, 0.25f, 0.25f, 1f));
		}
	}
}
