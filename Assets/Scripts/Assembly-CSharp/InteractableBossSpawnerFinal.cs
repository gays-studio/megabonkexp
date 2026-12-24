using System.Collections;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.Localization;
using UnityEngine;

public class InteractableBossSpawnerFinal : BaseInteractable
{
	private bool done;

	public GameObject preventObjectsSpawningHere;

	private new void Start()
	{
		preventObjectsSpawningHere.SetActive(false);
	}

	public override bool Interact()
	{
		if (done)
		{
			return false;
		}
		done = true;
		StartCoroutine(DoLoadNextStage());
		gameObject.tag = "Untagged";
		return true;
	}

	private IEnumerator DoLoadNextStage()
	{
		GameManager.Instance.cutscene = true;
		MyPlayer.Instance.TeleportPlayerNextStage();
		yield return new WaitForSeconds(2f);
		if (!MyPlayer.Instance.IsDead())
		{
			MapController.LoadFinalStage();
		}
	}

	public override string GetInteractString()
	{
		return LocalizationUtility.GetLocalizedString("Game_Interactables", "FINAL_BOSS");
	}

	public InteractableBossSpawnerFinal()
	{
	}
}
