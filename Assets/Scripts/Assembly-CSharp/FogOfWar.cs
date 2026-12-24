using Assets.Scripts.Actors.Player;
using UnityEngine;

public class FogOfWar : MonoBehaviour
{
	private void Update()
	{
		if (!(MyPlayer.Instance == null))
		{
			base.transform.position = MyPlayer.Instance.transform.position;
		}
	}
}
