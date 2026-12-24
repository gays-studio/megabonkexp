using Assets.Scripts.Inventory__Items__Pickups.Items;
using Cpp2IlInjected;
using UnityEngine.UI;

public class MicrowaveItemButton : MyButton
{
	public RawImage icon;

	private MicrowaveUi microwaveUi;

	private ItemData itemData;

	public void Set(MicrowaveUi microwaveUi, EItem eItem)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238A0B8) is corrupt (Mismatched instance parameter. Expecting an instance of DataManager, actually {'this' (function parameter, type MicrowaveItemButton)}) and cannot be created as IL.");
	}

	public void SelectUpgrade()
	{
		throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x238A199) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x238A430) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x238A440) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
	}

	public MicrowaveItemButton()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x238A460) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
