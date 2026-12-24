using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.UI.InGame.Rewards;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class MicrowaveUi : BaseEncounterWindow
{
	public GameObject itemPrefab;

	private List<MicrowaveItemButton> itemPrefabs;

	public TextMeshProUGUI t_price;

	public override void Open(EEncounter encounterType)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238A5F1) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238ADA5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SelectUpgrade(EItem eItem)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238A37F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void CloseScreen()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238AE92) is corrupt (Mismatched instance parameter. Expecting an instance of Assets.Scripts.UI.InGame.Levelup.EncounterWindows, actually {'this' (function parameter, type MicrowaveUi)}) and cannot be created as IL.");
	}

	public override void OnClose()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238AEA3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public override void ChooseOffer(int index)
	{
	}
}
