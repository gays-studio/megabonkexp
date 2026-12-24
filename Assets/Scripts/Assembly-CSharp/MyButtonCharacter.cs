using System;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyButtonCharacter : MyButton
{
	public GameObject hoverOverlay;

	public GameObject unavailableOverlay;

	public TextMeshProUGUI t_name;

	public RawImage i_icon;

	public GameObject requiresPurchaseOverlay;

	public TextMeshProUGUI t_price;

	public GameObject star;

	public CharacterData characterData;

	public Material lockedMaterial;

	public static Action<MyButtonCharacter> A_Confirm;

	public static Action<MyButtonCharacter> A_Select;

	public bool canUseCharacter;

	private CharacterData data;

	public string cantUseCharacterReason;

	private new void Awake()
	{
		UnlocksFooter.A_Purchased = (Action<UnlockableBase>)Delegate.Combine(UnlocksFooter.A_Purchased, new Action<UnlockableBase>(OnItemPurchased));
	}

	private void OnEnable()
	{
		if (!(data == null))
		{
			t_name.text = data.GetName();
		}
	}

	private void OnDestroy()
	{
		UnlocksFooter.A_Purchased = (Action<UnlockableBase>)Delegate.Remove(UnlocksFooter.A_Purchased, new Action<UnlockableBase>(OnItemPurchased));
	}

	private void OnItemPurchased(UnlockableBase unlockable)
	{
		SetCharacter(data);
	}

	public void SetCharacter(CharacterData data)
	{
		this.data = data;
		canUseCharacter = false;
		if (data == null || !data.isEnabled)
		{
			t_name.text = "???";
			i_icon.texture = IconManager.Instance.questionMark;
			characterData = null;
			cantUseCharacterReason = "Character not enabled..";
			return;
		}
		characterData = data;
		t_name.text = characterData.GetName();
		i_icon.texture = characterData.GetIcon();
		star.SetActive(SaveManager.Instance.progression.GetCharacterProgression(characterData.eCharacter).HasStar());
		if (MyAchievements.IsUnlocked(characterData, out var _))
		{
			i_icon.color = Color.white;
			canUseCharacter = true;
			if (MyAchievements.IsPurchased(characterData))
			{
				requiresPurchaseOverlay.SetActive(value: false);
				return;
			}
			requiresPurchaseOverlay.SetActive(value: true);
			t_price.text = string.Format("<size=110%><sprite name=silver></size> {0:N0}", characterData.GetPrice());
			return;
		}
		i_icon.color = Color.black;
		cantUseCharacterReason = LocalizationUtility.GetLocalizedString("PopupText", "CHARACTER_NOT_UNLOCKED");
		if (characterData.IsBlackedOutInCharacterSelectionScreen())
		{
			unavailableOverlay.SetActive(value: true);
			t_name.text = "??";
		}
	}

	public void Refresh()
	{
		SetCharacter(data);
	}

	public override void StartHover()
	{
		isHovering = true;
		hoverOverlay.SetActive(value: true);
		A_Select?.Invoke(this);
	}

	public override void StopHover()
	{
		isHovering = false;
		hoverOverlay.SetActive(value: false);
	}

	protected override void OnClick()
	{
	}

	private new void Update()
	{
		base.Update();
		if (isHovering && MyInputManager.GetButtonDown(MyInputManager.UISubmit) && ButtonManager.GetCurrentButton() == this)
		{
			PlaySfx();
			A_Confirm?.Invoke(this);
		}
	}
}
