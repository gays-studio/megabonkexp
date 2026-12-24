using System;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Chests;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Utility;

public static class InteractablesStatus
{
	public class InteractableStatusContainer
	{
		public int numTotal;

		public int numUsed;

		public string debugName;

		public InteractableStatusContainer(string debugName)
		{
			this.debugName = debugName;
		}

		public bool DisplayInDebug()
		{
			return true;
		}

		public bool IsDone()
		{
			return numUsed >= numTotal;
		}
	}

	public static Dictionary<string, InteractableStatusContainer> interactablesByName = new Dictionary<string, InteractableStatusContainer>();

	public static Action<string> A_InteractableUsed;

	public static Action<string> A_InteractableSpawned;

	public static void Init()
	{
		MapGenerationController.A_PreGeneration = (Action)Delegate.Combine(MapGenerationController.A_PreGeneration, new Action(PreMapGeneration));
		BaseInteractable.A_DebugSpawn = (Action<string>)Delegate.Combine(BaseInteractable.A_DebugSpawn, new Action<string>(OnInteractableSpawn));
		BaseInteractable.A_DebugDisable = (Action<string>)Delegate.Combine(BaseInteractable.A_DebugDisable, new Action<string>(OnInteractableDisable));
		DetectInteractables.A_Interacted = (Action<BaseInteractable, bool>)Delegate.Combine(DetectInteractables.A_Interacted, new Action<BaseInteractable, bool>(OnInteractableUse));
		ChargeShrine.A_Charged = (Action<bool>)Delegate.Combine(ChargeShrine.A_Charged, new Action<bool>(OnChargeShrineCharged));
		InteractableShadyGuy.A_ShadyGuyDone = (Action<InteractableShadyGuy>)Delegate.Combine(InteractableShadyGuy.A_ShadyGuyDone, new Action<InteractableShadyGuy>(OnShadyGuyUsed));
		InteractableMicrowave.A_Exploded = (Action)Delegate.Combine(InteractableMicrowave.A_Exploded, new Action(OnMicrowaveExplode));
		GameManager.A_DungeonEnded = (Action)Delegate.Combine(GameManager.A_DungeonEnded, new Action(OnDungeonEnded));
	}

	public static void Cleanup()
	{
		MapGenerationController.A_PreGeneration = (Action)Delegate.Remove(MapGenerationController.A_PreGeneration, new Action(PreMapGeneration));
		BaseInteractable.A_DebugSpawn = (Action<string>)Delegate.Remove(BaseInteractable.A_DebugSpawn, new Action<string>(OnInteractableSpawn));
		BaseInteractable.A_DebugDisable = (Action<string>)Delegate.Remove(BaseInteractable.A_DebugDisable, new Action<string>(OnInteractableDisable));
		DetectInteractables.A_Interacted = (Action<BaseInteractable, bool>)Delegate.Remove(DetectInteractables.A_Interacted, new Action<BaseInteractable, bool>(OnInteractableUse));
		ChargeShrine.A_Charged = (Action<bool>)Delegate.Remove(ChargeShrine.A_Charged, new Action<bool>(OnChargeShrineCharged));
		InteractableShadyGuy.A_ShadyGuyDone = (Action<InteractableShadyGuy>)Delegate.Remove(InteractableShadyGuy.A_ShadyGuyDone, new Action<InteractableShadyGuy>(OnShadyGuyUsed));
		InteractableMicrowave.A_Exploded = (Action)Delegate.Remove(InteractableMicrowave.A_Exploded, new Action(OnMicrowaveExplode));
		GameManager.A_DungeonEnded = (Action)Delegate.Remove(GameManager.A_DungeonEnded, new Action(OnDungeonEnded));
	}

	private static void PreMapGeneration()
	{
		interactablesByName.Clear();
	}

	private static void OnInteractableSpawn(string debugName)
	{
		if (!interactablesByName.ContainsKey(debugName))
		{
			interactablesByName[debugName] = new InteractableStatusContainer(debugName);
		}
		interactablesByName[debugName].numTotal++;
		A_InteractableSpawned?.Invoke(debugName);
	}

	private static void OnInteractableDisable(string debugName)
	{
		if (interactablesByName.ContainsKey(debugName))
		{
			interactablesByName[debugName].numTotal--;
		}
	}

	private static void OnInteractableUse(BaseInteractable interactable, bool success)
	{
		if (success && !(interactable.GetType() == typeof(InteractableMicrowave)))
		{
			string debugName = interactable.GetDebugName();
			if (interactablesByName.ContainsKey(debugName))
			{
				interactablesByName[debugName].numUsed++;
				A_InteractableUsed?.Invoke(debugName);
			}
		}
	}

	private static void OnChargeShrineCharged(bool whatever)
	{
		string debugName = ChargeShrine.debugName;
		if (interactablesByName.ContainsKey(debugName))
		{
			interactablesByName[debugName].numUsed++;
			A_InteractableUsed?.Invoke(debugName);
		}
	}

	private static void OnShadyGuyUsed(InteractableShadyGuy shadyGuy)
	{
		string debugName = InteractableShadyGuy.debugName;
		if (interactablesByName.ContainsKey(debugName))
		{
			interactablesByName[debugName].numUsed++;
			A_InteractableUsed?.Invoke(debugName);
		}
	}

	private static void OnMicrowaveExplode()
	{
		string debugName = InteractableMicrowave.debugName;
		if (interactablesByName.ContainsKey(debugName))
		{
			interactablesByName[debugName].numUsed++;
			A_InteractableUsed?.Invoke(debugName);
		}
	}

	private static void OnDungeonEnded()
	{
		interactablesByName.Remove(InteractableChest.debugNameCrypt);
		interactablesByName.Remove(InteractablePot.debugNameCrypt);
	}

	public static void PrintAll()
	{
		foreach (KeyValuePair<string, InteractableStatusContainer> item in interactablesByName)
		{
			MyLogger.LogError(item.Key + "- " + item.Value.numTotal);
		}
	}
}
