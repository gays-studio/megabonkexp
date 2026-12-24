using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class KillsAndGoldCounter : MonoBehaviour
{
	public TextMeshProUGUI t_gold;

	public TextMeshProUGUI t_kills;

	public TextMeshProUGUI t_silver;

	public TextMeshProUGUI t_chestPrice;

	private string killsString;

	private bool queuedKillsUpdate;

	private bool queuedGoldUpdate;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x236E3D5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x236E5AA) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x236EF95) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnInventoryInitialized(PlayerInventory inv)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x236E464) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x236F6F8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnRunStatChanged(string stat, float value)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x236F730) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void OnGoldIncrease(PlayerInventory inv, int amount)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x236EBA0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void UpdateKillCounter()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x236EB20) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void UpdateGoldCounter()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x236F4D2) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnSilverChange(int delta)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x236EBDA) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnChestPriceIncreased()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x236F68E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnSpawnFinished()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x236F780) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void OnStatsUpdated(EStat stat)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x236F794) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public KillsAndGoldCounter()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x236F7FB) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type KillsAndGoldCounter)}) and cannot be created as IL.");
	}
}
