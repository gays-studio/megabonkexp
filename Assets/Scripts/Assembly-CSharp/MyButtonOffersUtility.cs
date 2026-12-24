using Assets.Scripts.Actors.Player;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyButtonOffersUtility : MyButton
{
	public TextMeshProUGUI t_amount;

	public TextMeshProUGUI t_price;

	public GameObject disbaledOverlay;

	public MaskableGraphic background;

	public Color defaultColor;

	public Color hoverColor;

	private bool colorInited;

	private bool cantAfford;

	private float refreshedAtTime;

	private void SetColor(Color c)
	{
		if (!colorInited)
		{
			defaultColor = background.color;
			hoverColor = Color.Lerp(defaultColor, Color.black, 0.2f);
			colorInited = true;
		}
		background.color = c;
	}

	public void Enable()
	{
		disbaledOverlay.SetActive(false);
		GetButton().interactable = true;
	}

	public void Disable()
	{
		disbaledOverlay.SetActive(true);
		GetButton().interactable = true;
	}

	public override void StartHover()
	{
		SetColor(hoverColor);
		background.color = hoverColor;
		isHovering = true;
	}

	public override void StopHover()
	{
		SetColor(defaultColor);
		background.color = defaultColor;
		isHovering = false;
	}

	protected override void OnClick()
	{
		if (cantAfford && refreshedAtTime < Time.time)
		{
			AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "CANT_AFFORD"), new Vector3(base.transform.position.x, base.transform.position.y, 0f), MyColorUtility.interactDisabledOutlineColor, 0.75f);
		}
	}

	public void SetAmount(int n, int price)
	{
		t_amount.text = n.ToString();
		if (price > 0)
		{
			t_price.text = $"<sprite name=gold> {price}";
		}
		else
		{
			t_price.text = "";
		}
		cantAfford = n > 0 && (float)price > MyPlayer.Instance.inventory.gold;
		if (n > 0 && (float)price <= MyPlayer.Instance.inventory.gold)
		{
			Enable();
		}
		else
		{
			Disable();
		}
		t_price.enabled = n > 0;
		refreshedAtTime = Time.time;
	}

	public MyButtonOffersUtility()
	{
	}
}
