using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts._Data;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MyButton
{
	public RawImage icon;

	public TextMeshProUGUI t_name;

	public TextMeshProUGUI t_description;

	public TextMeshProUGUI t_level;

	public TextMeshProUGUI t_rarity;

	public RawImage iconBorder;

	public RawImage iconBackground;

	public Image background;

	public Image backgroundOverlay;

	public GameObject banishOverlay;

	private IUpgradable upgradable;

	private List<StatModifier> upgradeOffer;

	public UpgradePicker upgradePicker;

	public TomeSynergiesUi tomeSynergiesUi;

	private bool isItem;

	private ItemData itemData;

	private ERarity rarity;

	private int price;

	private bool canAfford;

	public GameObject overlayCantAfford;

	public void SetUpgrade(IUpgradable upgradable)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2382874) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void SetItem(ItemData itemData)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2382FCC) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void SetItemPriced(ItemData itemData, int price)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2383279) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void EnableButton()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238338D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SelectUpgrade()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23833FA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23839EB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2383A34) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
	}

	public UpgradeButton()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2383A80) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
