using Assets.Scripts.Actors.Player;
using UnityEngine;

public class AlignWithPlayerRotation : MonoBehaviour
{
	private void Update()
	{
		if (!(MyPlayer.Instance == null))
		{
			base.transform.up = MyPlayer.Instance.playerRenderer.transform.up;
		}
	}
}
