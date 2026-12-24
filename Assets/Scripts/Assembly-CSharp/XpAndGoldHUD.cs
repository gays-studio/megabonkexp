using Assets.Scripts.Saves___Serialization.SaveFiles;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;

public class XpAndGoldHUD : MonoBehaviour
{
	public XpAndGoldText xpText;

	public XpAndGoldText goldText;

	public XpAndGoldText silverText;

	private void Awake()
	{
		PlayerInventory.A_GoldChange += OnGoldIncrease;
		ProgressionSaveFile.A_SilverChanged += OnSilverChange;
		PlayerXp.A_XpAdded += OnXpIncrease;
	}

	private void OnDestroy()
	{
		PlayerInventory.A_GoldChange -= OnGoldIncrease;
		ProgressionSaveFile.A_SilverChanged -= OnSilverChange;
		PlayerXp.A_XpAdded -= OnXpIncrease;
	}

	private void OnGoldIncrease(PlayerInventory inv, int amount)
	{
		if (IsActive())
		{
			goldText.Add(amount);
		}
	}

	private void OnXpIncrease(PlayerXp pXp, int amount)
	{
		if (IsActive())
		{
			xpText.Add(amount);
		}
	}

	private void OnSilverChange(int amount)
	{
		if (IsActive())
		{
			silverText.Add(amount);
		}
	}

	private bool IsActive()
	{
		return SaveManager.Instance.config.cfVisualsSettings.xp_gold_hud == 1;
	}
}
