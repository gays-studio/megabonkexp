using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableGift : BaseInteractable
{
	public LocalizedString localizationOpenGift;

	public GameObject hatFloating;

	public GameObject fx;

	private bool done;

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2311664) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2311728) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InteractableGift()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2311740) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
