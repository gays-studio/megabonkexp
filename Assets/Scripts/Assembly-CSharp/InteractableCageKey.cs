using Assets.Scripts.Inventory__Items__Pickups.Items;
using Cpp2IlInjected;
using UnityEngine;

public class InteractableCageKey : BaseInteractable
{
	public GameObject fx;

	private bool done;

	public EItem eItem;

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230EC53) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230ED6F) is corrupt (Mismatched instance parameter. Expecting an instance of DataManager, actually {'this' (function parameter, type InteractableCageKey)}) and cannot be created as IL.");
	}

	public InteractableCageKey()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x230EDA0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
