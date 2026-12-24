using UnityEngine;

public class DisableObject : MonoBehaviour
{
	public float time;

	private void Start()
	{
		Invoke("DestroySelf", time);
	}

	private void DestroySelf()
	{
		base.gameObject.SetActive(value: false);
	}
}
