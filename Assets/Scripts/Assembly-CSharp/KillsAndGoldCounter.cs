using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.SaveFiles;
using TMPro;
using UnityEngine;

public class KillsAndGoldCounter : MonoBehaviour
{
	public TextMeshProUGUI t_gold;

	public TextMeshProUGUI t_kills;

	public TextMeshProUGUI t_silver;

	public TextMeshProUGUI t_chestPrice;

	private string killsString = EMyStat.kills.ToString();

	private bool queuedKillsUpdate;

	private bool queuedGoldUpdate;

	private void Start()
	{
		if (MyPlayer.Instance != null && MyPlayer.Instance.inventory != null)
		{
			OnInventoryInitialized(MyPlayer.Instance.inventory);
		}
	}

	private void Awake()
	{
		UpdateKillCounter();
		queuedGoldUpdate = true;
		OnSilverChange(0);
		PlayerInventory.A_GoldChange += OnGoldIncrease;
		ProgressionSaveFile.A_SilverChanged += OnSilverChange;
		MyPlayer.A_PlayerInventoryInitialized += OnInventoryInitialized;
		RunStats.A_StatChange += OnRunStatChanged;
		MoneyUtility.A_ChestPriceIncreased += OnChestPriceIncreased;
		SpawnPlayerPortal.A_PortalClosed += OnSpawnFinished;
		PlayerStatsNew.A_StatUpdate += OnStatsUpdated;
	}

	private void OnDestroy()
	{
		PlayerInventory.A_GoldChange -= OnGoldIncrease;
		ProgressionSaveFile.A_SilverChanged -= OnSilverChange;
		MyPlayer.A_PlayerInventoryInitialized -= OnInventoryInitialized;
		RunStats.A_StatChange -= OnRunStatChanged;
		MoneyUtility.A_ChestPriceIncreased -= OnChestPriceIncreased;
		SpawnPlayerPortal.A_PortalClosed -= OnSpawnFinished;
		PlayerStatsNew.A_StatUpdate -= OnStatsUpdated;
	}

	private void OnInventoryInitialized(PlayerInventory inv)
	{
		OnSilverChange(0);
		UpdateGoldCounter();
		UpdateKillCounter();
		OnChestPriceIncreased();
	}

	private void Update()
	{
		if (queuedKillsUpdate)
		{
			UpdateKillCounter();
		}
		if (queuedGoldUpdate)
		{
			UpdateGoldCounter();
		}
	}

	private void OnRunStatChanged(string stat, float value)
	{
		if (!(stat != killsString))
		{
			queuedKillsUpdate = true;
		}
	}

	private void OnGoldIncrease(PlayerInventory inv, int amount)
	{
		queuedGoldUpdate = true;
	}

	private void UpdateKillCounter()
	{
		queuedKillsUpdate = false;
		t_kills.text = $"<size=120%><sprite name=skull></size> {RunStats.GetStat(EMyStat.kills):N0}";
	}

	private void UpdateGoldCounter()
	{
		queuedGoldUpdate = false;
		int num = ((MyPlayer.Instance.inventory != null) ? Mathf.FloorToInt(MyPlayer.Instance.inventory.gold) : 0);
		t_gold.text = $"<size=110%><sprite name=gold></size> {num:N0}";
	}

	private void OnSilverChange(int delta)
	{
		int num = ((SaveManager.Instance != null) ? Mathf.FloorToInt(SaveManager.Instance.progression.silver) : 0);
		t_silver.text = $"<size=110%><sprite name=silver></size> {num:N0}";
	}

	private void OnChestPriceIncreased()
	{
		t_chestPrice.text = $"<size=115%><sprite name=chest></size><sprite name=gold>{MoneyUtility.GetChestPrice()}";
	}

	private void OnSpawnFinished()
	{
		OnChestPriceIncreased();
		Invoke("OnChestPriceIncreased", 0.1f);
	}

	private void OnStatsUpdated(EStat stat)
	{
		if (stat == EStat.ChestPriceMultiplier && PlayerStats.HasStats())
		{
			OnChestPriceIncreased();
		}
	}
}
