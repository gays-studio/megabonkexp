using System;
using System.Collections.Generic;
using Cpp2IlInjected;

public static class InteractablesStatus
{
	public class InteractableStatusContainer
	{
		public int numTotal;

		public int numUsed;

		public string debugName;

		public InteractableStatusContainer(string debugName)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2363F75) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		public bool DisplayInDebug()
		{
			return true;
		}

		public bool IsDone()
		{
			throw new AnalysisFailedException("An action of type GreaterThanOrEqualRegisterSetAction at (0x2364926) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}
	}

	public static Dictionary<string, InteractableStatusContainer> interactablesByName;

	public static Action<string> A_InteractableUsed;

	public static Action<string> A_InteractableSpawned;

	public static void Init()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2363100) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public static void Cleanup()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23637A0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private static void PreMapGeneration()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2363D2B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private static void OnInteractableSpawn(string debugName)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2363DC6) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private static void OnInteractableDisable(string debugName)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2363FB1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private static void OnInteractableUse(BaseInteractable interactable, bool success)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23640E0) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private static void OnChargeShrineCharged(bool whatever)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23642A5) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private static void OnShadyGuyUsed(InteractableShadyGuy shadyGuy)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23643D5) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private static void OnMicrowaveExplode()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2364505) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private static void OnDungeonEnded()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2364615) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static void PrintAll()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x236474A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	static InteractablesStatus()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23648CF) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
