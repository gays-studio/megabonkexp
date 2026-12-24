using Assets.Scripts.Actors.Player;
using UnityEngine;

public class LookAtPlayer : MonoBehaviour
{
	private float zoom;

	public Transform target;

	private void Update()
	{
		if (!(MyPlayer.Instance == null))
		{
			base.transform.LookAt(target);
		}
	}

	private void Zoom()
	{
		zoom = 6f;
		Time.timeScale = 0.5f;
	}

	public LookAtPlayer()
	{
		zoom = 20f;
	}
}
