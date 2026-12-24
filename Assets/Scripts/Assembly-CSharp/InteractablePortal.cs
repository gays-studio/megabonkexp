using System;
using System.Collections;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.Localization;
using UnityEngine;

public class InteractablePortal : BaseInteractable
{
	private bool done;

	private bool restarted;

	private void Awake()
	{
		MapController.A_NewRunStarted = (Action)Delegate.Combine(MapController.A_NewRunStarted, new Action(OnNewRunStarted));
	}

	private new void OnDestroy()
	{
		MapController.A_NewRunStarted = (Action)Delegate.Remove(MapController.A_NewRunStarted, new Action(OnNewRunStarted));
	}

	private void OnNewRunStarted()
	{
		restarted = true;
	}

	public override bool Interact()
	{
		if (done)
		{
			return false;
		}
		done = true;
		StartCoroutine(DoLoadNextStage());
		base.gameObject.tag = "Untagged";
		return true;
	}

	private IEnumerator DoLoadNextStage()
	{
		GameManager.Instance.cutscene = true;
		MyPlayer.Instance.TeleportPlayerNextStage();
		yield return new WaitForSeconds(2f);
		if (!restarted && !MyPlayer.Instance.IsDead())
		{
			MapController.LoadNextStage();
		}
	}

	public override string GetInteractString()
	{
		return LocalizationUtility.GetLocalizedString("Game_Interactables", "ENTER_PORTAL");
	}
}
