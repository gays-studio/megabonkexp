using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableBoombox : BaseInteractable
{
	public LocalizedString interactString;

	public GameObject alertIcon;

	private bool done;

	public GameObject fx;

	public AudioSource music;

	public Animator animator;

	public MusicPauseZone pauseZone;

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230E933) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override bool CanInteract()
	{
		throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x230E9E4) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230E9F8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InteractableBoombox()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x230EA10) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
