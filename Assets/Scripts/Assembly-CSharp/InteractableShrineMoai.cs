using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using UnityEngine;

public class InteractableShrineMoai : BaseInteractable
{
	public GameObject minimapIcon;

	public GameObject alertIcon;

	public bool done;

	public static string debugName;

	public override bool Interact()
	{
		if (done)
		{
			return false;
		}
		done = true;
		UiManager.Instance.encounterWindows.AddEncounter(EEncounter.Moai);
		UnityEngine.Object.Destroy(minimapIcon);
		UnityEngine.Object.Destroy(alertIcon);
		UnityEngine.Object.Destroy(this);
		return true;
	}

	public override string GetInteractString()
	{
		return LocalizationUtility.GetLocalizedString("Game_Interactables", "SHRINE_MOAI");
	}

	public override bool ShowInDebug()
	{
		return true;
	}

	public override string GetDebugName()
	{
		return debugName;
	}

	public InteractableShrineMoai()
	{
	}

	static InteractableShrineMoai()
	{
		debugName = "Moais";
	}
}
