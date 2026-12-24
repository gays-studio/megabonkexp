using Cpp2IlInjected;
using UnityEngine;

public class InteractableShrineMoai : BaseInteractable
{
	public GameObject minimapIcon;

	public GameObject alertIcon;

	public bool done;

	public static string debugName;

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230CBB3) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230CC80) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public override bool ShowInDebug()
	{
		return true;
	}

	public override string GetDebugName()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230CCBB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InteractableShrineMoai()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x230CD10) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static InteractableShrineMoai()
	{
		throw new AnalysisFailedException("No IL was generated.");
	}
}
