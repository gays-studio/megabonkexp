using System;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;

public class LevelupScreen : BaseEncounterWindow
{
	public static bool isLevelingUp;

	public GameObject window;

	public GameObject effects;

	public AudioSource audioLevel;

	public AudioSource audioShadyGuy;

	public GameObject button;

	public UpgradePicker upgradePicker;

	public UpgradeInventoryUI upgradeInventoryUi;

	public TextMeshProUGUI t_title;

	public TextMeshProUGUI t_description;

	public MyButtonOffersUtility b_skip;

	public MyButtonOffersUtility b_refresh;

	public MyButtonOffersUtility b_banish;

	public MyButtonNormal b_leave;

	public static Action A_LevelupEnabled;

	public static Action A_LevelUpClose;

	private int level;

	private int currentLevel;

	public Window windowScript;

	private static bool hasBanishes;

	private static bool hasRefreshes;

	private static bool hasSkips;

	private bool hasInitedThisStage;

	private EEncounter encounterType;

	public float refreshTime;

	private void TryInit()
	{
		if (!hasInitedThisStage && MapController.IsFirstStage())
		{
			hasBanishes = MyPlayer.Instance.inventory.banishes > 0;
			hasRefreshes = MyPlayer.Instance.inventory.refreshes > 0;
			hasSkips = MyPlayer.Instance.inventory.skips > 0;
			hasInitedThisStage = true;
		}
	}

	public void ShowLevelupScreen()
	{
		TryInit();
		window.SetActive(value: true);
		level++;
		if (encounterType == EEncounter.Levelup || encounterType == EEncounter.Moai)
		{
			audioLevel.Play();
			effects.SetActive(value: true);
		}
		else
		{
			audioShadyGuy.Play();
			effects.SetActive(value: false);
		}
		b_refresh.gameObject.SetActive(value: true);
		b_skip.gameObject.SetActive(value: true);
		b_banish.gameObject.SetActive(value: false);
		b_leave.gameObject.SetActive(value: false);
		switch (encounterType)
		{
		case EEncounter.Levelup:
			t_title.text = LocalizationUtility.GetLocalizedString("Game_Ui", "HEADER_LEVELUP");
			t_description.gameObject.SetActive(value: false);
			b_banish.gameObject.SetActive(value: true);
			break;
		case EEncounter.Moai:
		{
			t_title.text = LocalizationUtility.GetLocalizedString("Game_Ui", "HEADER_MOAI");
			int num = UnityEngine.Random.Range(0, 3);
			if (UnityEngine.Random.Range(0f, 1f) <= 0.01f)
			{
				num = 3;
			}
			t_description.gameObject.SetActive(value: true);
			t_description.text = GetMoaiText(num);
			upgradePicker.SetMoaiLuck(num);
			break;
		}
		case EEncounter.ShadyGuy:
			t_title.text = LocalizationUtility.GetLocalizedString("Game_Ui", "HEADER_SHADY");
			t_description.gameObject.SetActive(value: true);
			t_description.text = GetShadyGuyText();
			b_refresh.gameObject.SetActive(value: false);
			b_skip.gameObject.SetActive(value: false);
			b_leave.gameObject.SetActive(value: true);
			break;
		}
		RefreshUtilityButtons();
		upgradePicker.ShuffleUpgrades(encounterType);
		isLevelingUp = false;
		if (encounterType == EEncounter.Levelup)
		{
			isLevelingUp = true;
			A_LevelupEnabled?.Invoke();
		}
		if (upgradePicker.GetNumUpgrades() <= 0 && encounterType != EEncounter.ShadyGuy)
		{
			CloseLevelupScreen();
		}
	}

	private void Update()
	{
		if (window.activeInHierarchy && encounterType == EEncounter.ShadyGuy && MyInputManager.GetButtonDown(MyInputManager.UICancel))
		{
			CloseLevelupScreen();
		}
	}

	public void CloseLevelupScreen()
	{
		UiManager.Instance.encounterWindows.RewardFinished();
		upgradePicker.StopBanishMode();
	}

	public override void Open(EEncounter encounterType)
	{
		this.encounterType = encounterType;
		ShowLevelupScreen();
	}

	public override void OnClose()
	{
		isLevelingUp = false;
		window.SetActive(value: false);
		effects.SetActive(value: false);
		MyTime.Unpause();
		if (encounterType == EEncounter.Levelup)
		{
			A_LevelUpClose?.Invoke();
		}
	}

	public override void ChooseOffer(int index)
	{
	}

	public void Leave()
	{
		CloseLevelupScreen();
	}

	public void Skip()
	{
		if (GetSkips() > 0 && !(MyPlayer.Instance.inventory.gold < (float)GetShopToolPrice(GetSkipsUsed())))
		{
			MyPlayer.Instance.inventory.ChangeGold(-GetShopToolPrice(GetSkipsUsed()));
			MyPlayer.Instance.inventory.skips--;
			MyPlayer.Instance.inventory.skipsUsed++;
			CloseLevelupScreen();
		}
	}

	public void Refresh()
	{
		if (GetRefreshes() > 0 && !(MyPlayer.Instance.inventory.gold < (float)GetShopToolPrice(GetRefreshesUsed())))
		{
			MyPlayer.Instance.inventory.ChangeGold(-GetShopToolPrice(GetRefreshesUsed()));
			MyPlayer.Instance.inventory.refreshes--;
			MyPlayer.Instance.inventory.refreshesUsed++;
			RefreshUtilityButtons();
			upgradePicker.ShuffleUpgrades(encounterType);
		}
	}

	public void StartBanish()
	{
		if (GetBanishes() > 0 && !(MyPlayer.Instance.inventory.gold < (float)GetShopToolPrice(GetBanishesUsed())))
		{
			upgradePicker.StartBanishMode();
		}
	}

	public void Banish()
	{
		if (GetBanishes() > 0 && !(MyPlayer.Instance.inventory.gold < (float)GetShopToolPrice(GetBanishesUsed())))
		{
			MyPlayer.Instance.inventory.ChangeGold(-GetShopToolPrice(GetBanishesUsed()));
			DecrementBanishes();
			upgradePicker.StopBanishMode();
			CloseLevelupScreen();
		}
	}

	private int GetSkips()
	{
		return MyPlayer.Instance.inventory.skips;
	}

	private int GetRefreshes()
	{
		return MyPlayer.Instance.inventory.refreshes;
	}

	public int GetBanishes()
	{
		return MyPlayer.Instance.inventory.banishes;
	}

	private int GetSkipsUsed()
	{
		return MyPlayer.Instance.inventory.skipsUsed;
	}

	private int GetRefreshesUsed()
	{
		return MyPlayer.Instance.inventory.refreshesUsed;
	}

	public int GetBanishesUsed()
	{
		return MyPlayer.Instance.inventory.banishesUsed;
	}

	public void DecrementBanishes()
	{
		MyPlayer.Instance.inventory.banishes--;
		MyPlayer.Instance.inventory.banishesUsed++;
	}

	private void RefreshUtilityButtons()
	{
		if (MyPlayer.Instance.inventory.banishes > 0)
		{
			hasBanishes = true;
		}
		if (MyPlayer.Instance.inventory.skips > 0)
		{
			hasSkips = true;
		}
		if (MyPlayer.Instance.inventory.refreshes > 0)
		{
			hasRefreshes = true;
		}
		if (!hasSkips)
		{
			b_skip.gameObject.SetActive(value: false);
		}
		if (!hasBanishes)
		{
			b_banish.gameObject.SetActive(value: false);
		}
		if (!hasRefreshes)
		{
			b_refresh.gameObject.SetActive(value: false);
		}
		b_skip.SetAmount(GetSkips(), GetShopToolPrice(GetSkipsUsed()));
		b_refresh.SetAmount(GetRefreshes(), GetShopToolPrice(GetRefreshesUsed()));
		b_banish.SetAmount(GetBanishes(), GetShopToolPrice(GetBanishesUsed()));
	}

	public int GetShopToolPrice(int numUses)
	{
		if (numUses == 0)
		{
			return 0;
		}
		return Mathf.RoundToInt(5f * Mathf.Pow(2f, numUses - 1) + (float)(15 * (numUses - 1)));
	}

	private string GetMoaiText(int level)
	{
		return LocalizationUtility.GetLocalizedString("Game_Moai", $"MOAI_{level}_{UnityEngine.Random.Range(0, 3)}");
	}

	private string GetShadyGuyText()
	{
		return LocalizationUtility.GetLocalizedString("Game_ShadyGuy", $"SHADY_GUY_{UnityEngine.Random.Range(0, 14)}");
	}
}
