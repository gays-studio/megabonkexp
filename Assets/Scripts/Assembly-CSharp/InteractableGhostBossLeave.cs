using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableGhostBossLeave : BaseInteractable
{
	public LocalizedString stringLeave;

	private bool hasInteracted;

	private bool isBossDead;

	private Vector3 teleportPosition;

	private Vector3 teleportDir;

	public void OpenDoor()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2311360) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23113B8) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Teleport()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2311485) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23115D8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override bool CanInteract()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23115F4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetTeleportTransform(Vector3 pos, Vector3 dir)
	{
	}

	public InteractableGhostBossLeave()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2311630) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
