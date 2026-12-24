using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.UI.Localization;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class XpBarUI : MonoBehaviour
{
	public TextMeshProUGUI t_levelText;

	public RawImage xpBar;

	private Color defaultColor;

	public Material rainbow;

	private Material defaultMaterial;

	private float desiredRatio;

	private void Awake()
	{
		SetLevelText(0);
		defaultColor = xpBar.color;
		PlayerXp.A_XpAdded = (Action<PlayerXp, int>)Delegate.Combine(PlayerXp.A_XpAdded, new Action<PlayerXp, int>(OnXpIncrease));
		PlayerXp.A_LevelUp = (Action<int>)Delegate.Combine(PlayerXp.A_LevelUp, new Action<int>(OnLevelUp));
		LevelupScreen.A_LevelupEnabled = (Action)Delegate.Combine(LevelupScreen.A_LevelupEnabled, new Action(OnLevelupShow));
		LevelupScreen.A_LevelUpClose = (Action)Delegate.Combine(LevelupScreen.A_LevelUpClose, new Action(OnLevelupHide));
		MyPlayer.A_PlayerInventoryInitialized = (Action<PlayerInventory>)Delegate.Combine(MyPlayer.A_PlayerInventoryInitialized, new Action<PlayerInventory>(OnInventoryInitialized));
	}

	private void OnDestroy()
	{
		PlayerXp.A_XpAdded = (Action<PlayerXp, int>)Delegate.Remove(PlayerXp.A_XpAdded, new Action<PlayerXp, int>(OnXpIncrease));
		PlayerXp.A_LevelUp = (Action<int>)Delegate.Remove(PlayerXp.A_LevelUp, new Action<int>(OnLevelUp));
		LevelupScreen.A_LevelupEnabled = (Action)Delegate.Remove(LevelupScreen.A_LevelupEnabled, new Action(OnLevelupShow));
		LevelupScreen.A_LevelUpClose = (Action)Delegate.Remove(LevelupScreen.A_LevelUpClose, new Action(OnLevelupHide));
		MyPlayer.A_PlayerInventoryInitialized = (Action<PlayerInventory>)Delegate.Remove(MyPlayer.A_PlayerInventoryInitialized, new Action<PlayerInventory>(OnInventoryInitialized));
	}

	private void Start()
	{
		if (MyPlayer.Instance != null && MyPlayer.Instance.inventory != null)
		{
			Refresh(MyPlayer.Instance.inventory.playerXp);
		}
	}

	private void Refresh(PlayerXp playerXp)
	{
		OnXpIncrease(playerXp, 0);
		SetLevelText(playerXp.level);
	}

	private void SetLevelText(int level)
	{
		t_levelText.text = LocalizationUtility.GetLocalizedString("Game_HUD", "LEVEL", new Dictionary<string, string> { { "level", level.ToString() } });
	}

	private void OnInventoryInitialized(PlayerInventory pInventory)
	{
		Refresh(pInventory.playerXp);
	}

	private void OnXpIncrease(PlayerXp pXp, int amount)
	{
		int num = XpUtility.XpOnCurrentLevel(pXp.GetXpInt());
		int num2 = XpUtility.XpToNextLevelTotal(pXp.GetXpInt());
		desiredRatio = (float)num / (float)num2;
	}

	private void Update()
	{
		if (LevelupScreen.isLevelingUp)
		{
			xpBar.transform.localScale = Vector3.Lerp(xpBar.transform.localScale, Vector3.one, Time.deltaTime * 8f);
		}
		else
		{
			xpBar.transform.localScale = Vector3.Lerp(xpBar.transform.localScale, new Vector3(desiredRatio, 1f, 1f), Time.deltaTime * 8f);
		}
	}

	private void OnLevelUp(int level)
	{
		SetLevelText(level);
	}

	private void OnLevelupShow()
	{
		xpBar.material = rainbow;
	}

	private void OnLevelupHide()
	{
		xpBar.material = defaultMaterial;
		xpBar.transform.localScale = new Vector3(0f, 1f, 1f);
	}
}
