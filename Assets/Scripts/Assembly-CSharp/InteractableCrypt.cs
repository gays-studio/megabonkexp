using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine.Localization;

public class InteractableCrypt : BaseInteractable
{
	public LocalizedString stringOpen;

	public LocalizedString stringFailed;

	private Enemy bossEnemy;

	private bool isDone;

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2306EE3) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Teleport()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2307286) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void Update()
	{
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23076E8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool IsOpen()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23070EB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override bool CanInteract()
	{
		throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x2307704) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}

	public InteractableCrypt()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2307710) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
