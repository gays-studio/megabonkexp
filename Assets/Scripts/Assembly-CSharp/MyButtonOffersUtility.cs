using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyButtonOffersUtility : MyButton
{
	public TextMeshProUGUI t_amount;

	public TextMeshProUGUI t_price;

	public GameObject disbaledOverlay;

	public MaskableGraphic background;

	public Color defaultColor;

	public Color hoverColor;

	private bool colorInited;

	private bool cantAfford;

	private float refreshedAtTime;

	private void SetColor(Color c)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x239031F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Enable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23903BB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Disable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23903FB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x239044F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x239052C) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2390643) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetAmount(int n, int price)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2387E21) is corrupt (Mismatched instance parameter. Expecting an instance of System.Int32, actually {'this' (function parameter, type MyButtonOffersUtility)}) and cannot be created as IL.");
	}

	public MyButtonOffersUtility()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2390760) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
