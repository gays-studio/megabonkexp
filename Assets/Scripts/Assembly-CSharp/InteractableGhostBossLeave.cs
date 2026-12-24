using Assets.Scripts.Actors.Player;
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
		isBossDead = true;
	}

	public override bool Interact()
	{
		hasInteracted = true;
		MyPlayer.Instance.isTeleporting = true;
		TransitionUI.Instance.StartTransition(Teleport, 0.25f, 0f);
		return true;
	}

	private void Teleport()
	{
		MyPlayer.Instance.isTeleporting = false;
		MyPlayer.Instance.playerMovement.TeleportPlayerBackToBounds(teleportPosition);
		MyPlayer.Instance.playerInput.SetSpawnDirection(teleportDir);
		RsgController.Instance.ClearMap();
		RsgController.Instance.roomBoss.gameObject.SetActive(false);
	}

	public override string GetInteractString()
	{
		return stringLeave.GetLocalizedString();
	}

	public override bool CanInteract()
	{
		if (!hasInteracted)
		{
			return isBossDead;
		}
		return false;
	}

	public void SetTeleportTransform(Vector3 pos, Vector3 dir)
	{
		teleportPosition = pos;
		teleportDir = -dir;
	}

	public InteractableGhostBossLeave()
	{
	}
}
