using System;
using Assets.Scripts.Actors.Player;
using UnityEngine;

[CreateAssetMenu(menuName = "Me/Progression/Challenge/ChallengeModifiers/Smol boi", order = 1)]
public class ChallengeModifierSmolBoi : ChallengeModifier
{
	public override void Init(ChallengeData challengeData)
	{
		MyPlayer.A_PlayerInventoryInitialized = (Action<PlayerInventory>)Delegate.Combine(MyPlayer.A_PlayerInventoryInitialized, new Action<PlayerInventory>(OnPlayerInit));
	}

	public override void Cleanup()
	{
		MyPlayer.A_PlayerInventoryInitialized = (Action<PlayerInventory>)Delegate.Remove(MyPlayer.A_PlayerInventoryInitialized, new Action<PlayerInventory>(OnPlayerInit));
	}

	private void OnPlayerInit(PlayerInventory obj)
	{
		MyPlayer.Instance.RefreshSize(DataManager.Instance.GetCharacterData(MyPlayer.Instance.character), MyPlayer.Instance.spawnDir, 0.5f);
	}
}
