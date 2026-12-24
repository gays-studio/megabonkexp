using System;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Cpp2IlInjected;
using UnityEngine;

public abstract class BaseInteractable : MonoBehaviour
{
	public bool isItemSource;

	private Outline outline;

	protected DetectInteractables detectInteractables;

	public Vector3 textOffset;

	private Vector3 textOffsetCalculated;

	public static Action<string> A_DebugSpawn;

	public static Action<string> A_DebugDisable;

	public bool showOutline;

	protected void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FCF7F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void StartHover(DetectInteractables detectInteractables)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2303A6A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected void RefreshInteractable()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2303B87) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void StopHover()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2303C28) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	protected void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2303CF7) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public abstract bool Interact();

	public abstract string GetInteractString();

	public virtual Color GetColor()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2303D5A) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public virtual bool CanInteract()
	{
		return true;
	}

	public Vector3 GetOffset()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2303D7A) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public virtual bool ShowInDebug()
	{
		return 0 != 0;
	}

	public virtual string GetDebugName()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2303DA8) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
	}

	protected BaseInteractable()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22FE070) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
