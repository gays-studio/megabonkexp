using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Pool;

public class ReturnToPool : MonoBehaviour
{
	private float timeout;

	private float returnTime;

	public ObjectPool<GameObject> pool;

	public void SetTime(float timeout, ObjectPool<GameObject> pool)
	{
		this.timeout = timeout;
		this.pool = pool;
		base.gameObject.SetActive(true);
		returnTime = MyTime.time + timeout;
	}

	private void OnEnable()
	{
		returnTime = MyTime.time + timeout;
	}

	private void Update()
	{
		if (!(MyTime.time < returnTime))
		{
			base.gameObject.SetActive(false);
			pool.Release(base.gameObject);
		}
	}
}
