using System;
using UnityEngine;

public class DestroyObject : MonoBehaviour
{
	public float time;

	public Action OnDestroy;

	private void Start()
	{
		Invoke("DestroySelf", time);
	}

	private void DestroySelf()
	{
		OnDestroy?.Invoke();
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
