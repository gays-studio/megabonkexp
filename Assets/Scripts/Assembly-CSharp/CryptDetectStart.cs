using Assets.Scripts.Actors.Player;
using UnityEngine;

public class CryptDetectStart : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (!(other.gameObject != MyPlayer.Instance.gameObject) && !(GameManager.Instance == null))
		{
			GameManager.Instance.StartDungeonTimer();
		}
	}
}
