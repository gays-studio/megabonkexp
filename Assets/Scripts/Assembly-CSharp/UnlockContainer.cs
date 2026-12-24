using System;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UnlockContainer : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
	public UnlockableBase unlockable;

	public RawImage icon;

	public RawImage fullReleaseOnly;

	public RawImage backgroundLocked;

	public RawImage backgroundUnlocked;

	public Texture t_unknown;

	public string requirementsString;

	public bool isUnlocked;

	public bool fullGameOnly;

	public bool isPurchased;

	public GameObject notPurchasedOverlay;

	public TextMeshProUGUI t_price;

	public GameObject alert;

	public GameObject activationToggle;

	public GameObject activationToggleCheckmark;

	public GameObject unactivatedOverlay;

	private Button button;

	public static Action<UnlockContainer> A_Selected;

	public static Action<UnlockContainer> A_Clicked;

	public Color defaultBackgroundColor;

	public bool visualsOnlyNoButton;

	public static Action A_RemovedAlert;

	private void Awake()
	{
		button = GetComponent<Button>();
		UnlocksFooter.A_Purchased += OnPurchased;
	}

	private void OnDestroy()
	{
		UnlocksFooter.A_Purchased -= OnPurchased;
	}

	private void OnEnable()
	{
		if (unlockable != null)
		{
			Set(unlockable);
		}
	}

	public void Set(UnlockableBase unlockable)
	{
		this.unlockable = unlockable;
		icon.enabled = true;
		backgroundUnlocked.color = GetBackgroundColor(unlockable);
		if (unlockable == null || !unlockable.isEnabled)
		{
			fullGameOnly = true;
			isUnlocked = false;
		}
		else
		{
			fullGameOnly = false;
			isUnlocked = MyAchievements.IsUnlocked(unlockable, out requirementsString);
		}
		fullReleaseOnly.gameObject.SetActive(fullGameOnly);
		if (fullGameOnly || unlockable == null)
		{
			icon.texture = t_unknown;
		}
		else
		{
			icon.texture = unlockable.GetIcon();
		}
		backgroundUnlocked.color = GetBackgroundColor(unlockable);
		isPurchased = MyAchievements.IsPurchased(unlockable);
		if (notPurchasedOverlay != null)
		{
			notPurchasedOverlay.SetActive(isUnlocked && !isPurchased);
			if (unlockable != null)
			{
				t_price.text = $"<size=110%><sprite name=silver></size> {unlockable.GetPrice():N0}";
			}
		}
		if (alert != null)
		{
			if (unlockable != null)
			{
				alert.SetActive(SaveManager.Instance.progression.newUnlockables.Contains(unlockable.GetInternalName()));
			}
			else
			{
				alert.SetActive(false);
			}
		}
		SetUnlocked(isUnlocked);
		if (!(activationToggle != null))
		{
			return;
		}
		bool flag = isPurchased && MyAchievements.CanToggleActivation(unlockable);
		activationToggle.SetActive(flag);
		if (!flag)
		{
			unactivatedOverlay.SetActive(false);
		}
		if (activationToggle.gameObject.activeSelf)
		{
			activationToggleCheckmark.SetActive(MyAchievements.IsActivated(unlockable));
			unactivatedOverlay.SetActive(!activationToggleCheckmark.activeSelf);
		}
	}

	public void SetEmpty()
	{
		icon.enabled = false;
		notPurchasedOverlay.SetActive(false);
	}

	public void SetUnlocked(bool isUnlocked)
	{
		icon.color = (isUnlocked ? Color.white : Color.black);
		backgroundLocked.gameObject.SetActive(!isUnlocked);
		backgroundUnlocked.gameObject.SetActive(isUnlocked);
	}

	public void SetAchievement(MyAchievement ach)
	{
		isUnlocked = ach != null && MyAchievements.IsUnlocked(ach);
		SetUnlocked(isUnlocked);
		icon.enabled = true;
		if (ach != null)
		{
			icon.texture = ach.GetIcon();
		}
		else
		{
			icon.texture = IconManager.Instance.questionMark;
		}
	}

	private Color GetBackgroundColor(UnlockableBase unlockable)
	{
		if (unlockable == null)
		{
			return defaultBackgroundColor;
		}
		if (unlockable is ItemData itemData)
		{
			return Color.Lerp(itemData.GetColor(), Color.white, 0.25f);
		}
		return defaultBackgroundColor;
	}

	public void OnSelect(BaseEventData eventData)
	{
		if (visualsOnlyNoButton)
		{
			return;
		}
		if (SaveManager.Instance?.progression?.newUnlockables != null && unlockable != null && SaveManager.Instance.progression.newUnlockables.Contains(unlockable.GetInternalName()))
		{
			SaveManager.Instance.progression.newUnlockables.Remove(unlockable.GetInternalName());
			alert.SetActive(false);
			A_RemovedAlert?.Invoke();
		}
		A_Selected?.Invoke(this);
	}

	public void ToggleActivation()
	{
		if (!(activationToggle == null) && MyAchievements.IsPurchased(unlockable) && MyAchievements.CanToggleActivation(unlockable))
		{
			bool flag = MyAchievements.IsActivated(unlockable);
			activationToggleCheckmark.SetActive(!flag);
			unactivatedOverlay.SetActive(!activationToggleCheckmark.activeSelf);
			if (flag)
			{
				SaveManager.Instance.progression.inactivated.Add(unlockable.GetInternalName());
			}
			else
			{
				SaveManager.Instance.progression.inactivated.Remove(unlockable.GetInternalName());
			}
		}
	}

	private void OnPurchased(UnlockableBase unlockable)
	{
		if (unlockable == this.unlockable)
		{
			Set(unlockable);
		}
	}
}
