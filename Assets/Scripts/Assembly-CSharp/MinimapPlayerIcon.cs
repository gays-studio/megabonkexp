using Assets.Scripts.Actors.Player;
using UnityEngine;

public class MinimapPlayerIcon : MonoBehaviour
{
	private void Update()
	{
		if (!(MyPlayer.Instance == null))
		{
			base.transform.rotation = Quaternion.Euler(90f, MyPlayer.Instance.playerMovement.orientation.transform.rotation.eulerAngles.y, 0f);
		}
	}
}
