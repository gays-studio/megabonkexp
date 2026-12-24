using Assets.Scripts.Actors.Player;
using UnityEngine;

public class MusicPauseZone : MonoBehaviour
{
	public float radius;

	private float nextCheckTime;

	private float checkDelay = 0.1f;

	private void Update()
	{
		if (!(Time.time < nextCheckTime))
		{
			nextCheckTime = Time.time + checkDelay;
			if (!(MyPlayer.Instance == null))
			{
				bool flag = Vector3.Distance(base.transform.position, MyPlayer.Instance.transform.position) < radius;
				MusicController.Instance.RegisterZoneInfluence(this, flag ? 0.12f : 1f);
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.DrawWireSphere(base.transform.position, radius);
	}
}
