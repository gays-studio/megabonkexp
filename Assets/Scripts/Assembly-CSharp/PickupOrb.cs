using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Utility;
using UnityEngine;

public class PickupOrb : MonoBehaviour
{
	public GameObject hitEffect;

	public TrailRenderer trail;

	public ParticleSystem[] particleSystems;

	public Rigidbody rb;

	public EPickup ePickup;

	private float timeoutAtTime;

	private bool isDone;

	private void Awake()
	{
		timeoutAtTime = MyTime.time + 10f;
	}

	private void Update()
	{
		if (MyTime.time >= timeoutAtTime)
		{
			Timeout();
		}
	}

	public void Set(EPickup ePickup)
	{
		this.ePickup = ePickup;
		ParticleSystem[] array = particleSystems;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].startColor = MyColorUtility.PickupToColor(ePickup);
		}
		trail.startColor = MyColorUtility.PickupToColor(ePickup);
		trail.endColor = trail.startColor;
		Vector3 normalized = (Vector3.up + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.2f).normalized;
		rb.AddForce(normalized * 15f, ForceMode.Impulse);
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!isDone)
		{
			isDone = true;
			trail.emitting = false;
			ParticleSystem[] array = particleSystems;
			foreach (ParticleSystem obj in array)
			{
				obj.Clear();
				obj.Stop();
			}
			PickupManager.Instance.SpawnPickup(ePickup, base.transform.position, 1, useRandomOffsetPosition: true, 0.2f);
			UnityEngine.Object.Destroy(base.gameObject, 1f);
			hitEffect.SetActive(value: true);
		}
	}

	private void Timeout()
	{
		isDone = true;
		trail.emitting = false;
		ParticleSystem[] array = particleSystems;
		foreach (ParticleSystem obj in array)
		{
			obj.Clear();
			obj.Stop();
		}
		UnityEngine.Object.Destroy(base.gameObject, 0.1f);
	}
}
