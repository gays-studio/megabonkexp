using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableCage : BaseInteractable
{
	public GameObject fx;

	private bool done;

	public AudioSource audioSource;

	public GameObject monke;

	public LocalizedString localizedString;

	public MeshRenderer meshRenderer;

	public BoxCollider collider;

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230EA50) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override bool CanInteract()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230EB40) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230EBF8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool HasKey()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230EB6B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InteractableCage()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x230EC10) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
