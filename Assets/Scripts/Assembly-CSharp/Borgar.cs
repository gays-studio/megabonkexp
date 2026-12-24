using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;

public class Borgar : MonoBehaviour
{
	private int flatHeal;

	private float ratioHeal;

	private float timeoutAtTime;

	private float timeoutTime = 30f;

	public void Set(int flatHeal, float ratioHeal)
	{
		this.flatHeal = flatHeal;
		this.ratioHeal = ratioHeal;
		timeoutAtTime = MyTime.time + timeoutTime;
	}

	private void FixedUpdate()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
		{
			PlayerHealth playerHealth = MyPlayer.Instance.inventory.playerHealth;
			int num = (int)Mathf.Max(flatHeal, (float)playerHealth.GetCombinedMaxHp() * ratioHeal);
			playerHealth.Heal(num);
			DestroyBorgar();
			GameObject gameObject = PoolManager.Instance.eatPool.Get();
			if (gameObject != null)
			{
				gameObject.transform.position = base.transform.position;
				gameObject.SetActive(true);
			}
		}
	}

	private void Update()
	{
		if (MyTime.time > timeoutAtTime)
		{
			DestroyBorgar();
		}
	}

	private void DestroyBorgar()
	{
		if (base.gameObject.activeInHierarchy)
		{
			base.gameObject.SetActive(false);
			PoolManager.Instance.borgorPool.Release(base.gameObject);
		}
	}
}
