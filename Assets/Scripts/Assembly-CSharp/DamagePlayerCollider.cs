using Assets.Scripts.Actors.Player;
using Assets.Scripts.Utility;
using UnityEngine;

public class DamagePlayerCollider : MonoBehaviour
{
	public float knockbackForce;

	public float damage;

	public float refreshTime;

	private float readyAtTime;

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.layer == LayerMask.NameToLayer("Player") && !(readyAtTime > MyTime.time))
		{
			Vector3 normalized = (collision.transform.position - transform.position + Vector3.up * 0.25f).normalized;
			MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, knockbackForce, normalized, false, "Cactus");
			readyAtTime = MyTime.time + refreshTime;
		}
	}

	public DamagePlayerCollider()
	{
		knockbackForce = 10f;
		damage = 2f;
		refreshTime = 0.5f;
	}
}
