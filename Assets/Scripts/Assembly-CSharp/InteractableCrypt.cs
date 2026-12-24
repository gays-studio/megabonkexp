using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Localization;

public class InteractableCrypt : BaseInteractable
{
	public LocalizedString stringOpen;

	public LocalizedString stringFailed;

	private Enemy bossEnemy;

	private bool isDone;

	public override bool Interact()
	{
		if (isDone)
		{
			return false;
		}
		if (IsOpen())
		{
			isDone = true;
			MyPlayer.Instance.isTeleporting = true;
			TransitionUI.Instance.StartTransition(Teleport, 0.25f, 0f);
			AudioManager.Instance.PlayDungeonDoorEnter();
			MyPlayer.Instance.minimapCameraScript.RemoveArrow(base.transform);
			return true;
		}
		AlwaysUi.Instance.UiTextPopup.SetText(stringFailed.GetLocalizedString(), new Vector3((float)Screen.width * 0.55f, (float)Screen.height * 0.55f, 0f), MyColorUtility.interactDisabledOutlineColor, 0.75f);
		return false;
	}

	private void Teleport()
	{
		int mapSeed = MapGenerationController.mapSeed;
		RsgController.Instance.Generate(mapSeed + 1, RsgController.EDungeonType.BossDungeon, out var traversalTime);
		Transform playerTeleportTransform = RsgController.Instance.roomBoss.playerTeleportTransform;
		RsgController.Instance.rsgEnd.SetTeleportTransform(playerTeleportTransform.position, playerTeleportTransform.forward, playerTeleportTransform.forward);
		GameManager.Instance.StartDungeon(traversalTime);
		MyPlayer.Instance.isTeleporting = false;
		Vector3 forward = RsgController.Instance.rsgStart.spawnTransform.forward;
		MyPlayer.Instance.TeleportPlayerImmediate(RsgController.Instance.rsgStart.spawnTransform.position, forward, forward);
		foreach (KeyValuePair<uint, Enemy> enemy in EnemyManager.Instance.enemies)
		{
			Enemy value = enemy.Value;
			if (!(value == null) && !value.IsDead())
			{
				value.ReleaseToPoolNextFrame();
			}
		}
		MyTime.finalSwarmTimer = 0f;
		MyTime.stageTimer = 0f;
		EnemyManager.Instance.summonerController.StopFinalSwarm();
	}

	private void Update()
	{
	}

	public override string GetInteractString()
	{
		return stringOpen.GetLocalizedString();
	}

	private bool IsOpen()
	{
		return MyPlayer.Instance.inventory.itemInventory.GetAmount(EItem.CryptKey) > 3;
	}

	public override bool CanInteract()
	{
		return !isDone;
	}

	public InteractableCrypt()
	{
	}
}
