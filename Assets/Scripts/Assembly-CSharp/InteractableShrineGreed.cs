using Assets.Scripts.UI.InGame.Rewards;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableShrineGreed : BaseInteractable
{
	public LocalizedString localizationName;

	public GameObject minimapIcon;

	public GameObject alertIcon;

	private bool done;

	public GameObject fx;

	public GameObject fxLoop;

	public EffectStat statEffect;

	public static string debugName;

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230C692) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override bool CanInteract()
	{
		throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x230C844) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230C858) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override bool ShowInDebug()
	{
		return true;
	}

	public override string GetDebugName()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230C89B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InteractableShrineGreed()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x230C8F0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static InteractableShrineGreed()
	{
		throw new AnalysisFailedException("No IL was generated.");
	}
}
