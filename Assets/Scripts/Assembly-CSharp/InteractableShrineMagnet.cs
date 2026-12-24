using Cpp2IlInjected;
using UnityEngine;

public class InteractableShrineMagnet : BaseInteractable
{
	public GameObject minimapIcon;

	public GameObject shrineIcon;

	private bool done;

	public GameObject interactFx;

	public static string debugName;

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230C993) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230CA80) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public override bool ShowInDebug()
	{
		return true;
	}

	public override string GetDebugName()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230CABB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InteractableShrineMagnet()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x230CB10) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static InteractableShrineMagnet()
	{
		throw new AnalysisFailedException("No IL was generated.");
	}
}
