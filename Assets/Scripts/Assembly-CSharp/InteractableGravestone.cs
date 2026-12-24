using Assets.Scripts.UI.InGame.Rewards;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableGravestone : BaseInteractable
{
	public LocalizedString localizationName;

	private bool done;

	public GameObject fx;

	public EffectStat[] statEffects;

	private static int numInteractions;

	public static string debugName;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2307F1B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2307FC3) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override bool CanInteract()
	{
		throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x2308234) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2308248) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override bool ShowInDebug()
	{
		return true;
	}

	public override string GetDebugName()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230828B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InteractableGravestone()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23082E0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static InteractableGravestone()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x230833E) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}
}
