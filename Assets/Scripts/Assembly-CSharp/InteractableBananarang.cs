using Cpp2IlInjected;
using UnityEngine;

public class InteractableBananarang : BaseInteractable
{
	public GameObject fx;

	private bool done;

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230E768) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230E8E0) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public InteractableBananarang()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x230E8F0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
