using System.Collections;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Steam;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using UnityEngine;

public class InteractablePortalFinal : BaseInteractable
{
	private bool done;

	public GameObject cameraCircling;

	public override bool Interact()
	{
		if (done)
		{
			return false;
		}
		done = true;
		StartCoroutine(DoFinishGame());
		base.gameObject.tag = "Untagged";
		return true;
	}

	private IEnumerator DoFinishGame()
	{
		GameManager.Instance.cutscene = true;
		MyPlayer.Instance.TeleportPlayerNextStage();
		GameManager.Instance.OnTeleportAway();
		yield return new WaitForSeconds(2f);
		MyTime.Pause();
		TransitionUI.Instance.StartTransition(delegate
		{
			PlayerCamera.Instance.gameObject.SetActive(false);
			cameraCircling.gameObject.SetActive(true);
			UiManager.Instance.hud.SetActive(false);
		});
		Leaderboards.UploadScore(RunStats.GetStat(EMyStat.kills));
		SaveManager.Instance.progression.menuMeta.GetMapProgress(MapController.currentMap.eMap).SetKills(RunStats.GetStat(EMyStat.kills));
		SaveManager.Instance.progression.menuMeta.GetMapProgress(MapController.currentMap.eMap).OnRunFinished(MyPlayer.Instance.character, victory: true, MapController.runConfig.mapTierIndex);
		yield return new WaitForSeconds(3f);
		UiManager.Instance.deathScreen.ShowStats();
	}

	public override string GetInteractString()
	{
		return LocalizationUtility.GetLocalizedString("Game_Interactables", "FINAL_PORTAL");
	}
}
