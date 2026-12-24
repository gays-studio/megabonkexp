using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableCryptLeave : BaseInteractable
{
	public LocalizedString stringLeave;

	private bool hasInteracted;

	public static Action<float> A_FirstDungeonCompleted;

	private RsgController.EDungeonType dungeonType;

	private Vector3 teleportPosition;

	private Vector3 teleportDir;

	private Vector3 teleportDirCamera;

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x230EE04) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void SetType(RsgController.EDungeonType dungeonType)
	{
	}

	private void Teleport()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230EF82) is corrupt (Mismatched instance parameter. Expecting an instance of GameManager, actually {'this' (function parameter, type InteractableCryptLeave)}) and cannot be created as IL.");
	}

	private void Update()
	{
	}

	private void ShowTime()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230F305) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230F848) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override bool CanInteract()
	{
		throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x230F864) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}

	public void SetTeleportTransform(Vector3 pos, Vector3 dir, Vector3 cameraDir)
	{
	}

	public InteractableCryptLeave()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x230F870) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
