using System;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.HUD.Chatbox;
using Assets.Scripts.Utility;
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
		hasInteracted = true;
		MyPlayer.Instance.isTeleporting = true;
		AudioManager.Instance.PlayDungeonDoorEnter();
		TransitionUI.Instance.StartTransition(Teleport, 0.25f, 0f);
		return true;
	}

	public void SetType(RsgController.EDungeonType dungeonType)
	{
		this.dungeonType = dungeonType;
	}

	private void Teleport()
	{
		GameManager.Instance.StopDungeon();
		MyPlayer.Instance.isTeleporting = false;
		MyPlayer.Instance.TeleportPlayerImmediate(teleportPosition, teleportDir, teleportDirCamera, 20f);
		if (dungeonType == RsgController.EDungeonType.BossDungeon)
		{
			RsgController.Instance.roomBoss.Activate();
			MusicController.Instance.StopMusic();
		}
		else
		{
			if (!ChallengesTracker.HasChallengeModifier("crypt"))
			{
				UiManager.Instance.mapTile.StartAnimation();
			}
			ShowTime();
			UiManager.Instance.objective.GraveyardKeys();
			A_FirstDungeonCompleted?.Invoke(MyTime.cryptTimer);
		}
		RsgController.Instance.ClearMap();
	}

	private void Update()
	{
	}

	private void ShowTime()
	{
		float cryptTimer = MyTime.cryptTimer;
		float num = 0f;
		bool flag = false;
		if (SaveManager.Instance?.stats?.times != null)
		{
			num = SaveManager.Instance.stats.times[ESpeedrunTime.Crypt];
			if (num > cryptTimer || num == 0f)
			{
				SaveManager.Instance.stats.times[ESpeedrunTime.Crypt] = cryptTimer;
				SaveManager.Instance.SaveStats();
				flag = true;
			}
		}
		float num2 = cryptTimer - num;
		string text = (flag ? MyColorUtility.positiveColorString : MyColorUtility.negativeColorString);
		string text2 = "Escape time: " + TimerUtility.TimerToString(cryptTimer) + "!";
		if (flag)
		{
			string text3 = "<color=#" + MyColorUtility.ColorToHex(MyColorUtility.GetItemRarityColor(EItemRarity.Legendary)) + ">";
			text2 = "[PB] Escape time: " + text3 + TimerUtility.TimerToString(cryptTimer) + "</color>!";
		}
		if (num > 0f)
		{
			string text4 = num2.ToString("F2");
			if (num2 >= 0f)
			{
				text4 = "+" + text4;
			}
			text2 = text2 + " (<color=" + text + ">" + text4 + "</color>)";
		}
		UiManager.Instance.feed.SetFeed(text2, 8.5f);
	}

	public override string GetInteractString()
	{
		return stringLeave.GetLocalizedString();
	}

	public override bool CanInteract()
	{
		return !hasInteracted;
	}

	public void SetTeleportTransform(Vector3 pos, Vector3 dir, Vector3 cameraDir)
	{
		teleportPosition = pos;
		teleportDir = dir;
		teleportDirCamera = cameraDir;
	}

	public InteractableCryptLeave()
	{
	}
}
