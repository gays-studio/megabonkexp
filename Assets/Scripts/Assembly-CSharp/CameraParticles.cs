using Assets.Scripts.Actors.Player;
using UnityEngine;

public class CameraParticles : MonoBehaviour
{
	private void Update()
	{
		if (!(MyPlayer.Instance == null))
		{
			base.transform.position = MyPlayer.Instance.transform.position;
		}
	}
}
