using Assets.Scripts.Actors.Player;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Ladder : MonoBehaviour
{
	private void OnTriggerStay(Collider other)
	{
		if (other.gameObject == MyPlayer.Instance.gameObject)
		{
			MyPlayer.Instance.playerMovement.RefreshLadder(base.transform);
		}
	}
}
