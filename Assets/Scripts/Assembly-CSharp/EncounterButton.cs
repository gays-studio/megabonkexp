using Assets.Scripts.UI.InGame.Rewards;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EncounterButton : MyButton
{
	public GameObject rarityContainer;

	public Image background;

	public Image selectedOverlay;

	public RawImage iconBorder;

	public RawImage iconBackground;

	public TextMeshProUGUI t_description;

	public TextMeshProUGUI t_rarity;

	public int index;

	private EncounterUi encounterUi;

	private bool canAccept;

	private string cantAcceptReason;

	public void Init(EncounterUi encounterUi, int index)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2388FA8) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	public void SetOffer(EncounterOffer offer, bool showRarity)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238901A) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type EncounterButton)}) and cannot be created as IL.");
	}

	private void TimeoutButton(float time)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2389253) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void EnableButton()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23892BD) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetDeclineOffer(int numOffers)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2389337) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type EncounterButton)}) and cannot be created as IL.");
	}

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2389491) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23894B1) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23894FB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public EncounterButton()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23895A0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
