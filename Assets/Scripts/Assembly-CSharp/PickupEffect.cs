using Assets.Scripts.Actors.Player;
using Assets.Scripts.Objects.Pooling;
using UnityEngine;

public class PickupEffect : MonoBehaviour
{
	private float time = 0.3f;

	private void OnEnable()
	{
		MyPlayer player = GameManager.Instance.GetPlayer();
		if (player != null)
		{
			base.transform.SetParent(player.transform);
		}
		Invoke("DisableSelf", time);
	}

	private void DisableSelf()
	{
		if (base.gameObject.activeInHierarchy)
		{
			base.transform.SetParent(null);
			base.gameObject.SetActive(value: false);
			PoolManager.Instance.pickupeffectPool.Release(base.gameObject);
		}
	}
}
