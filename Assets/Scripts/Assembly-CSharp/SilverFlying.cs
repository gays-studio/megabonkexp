using Assets.Scripts.Actors.Player;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class SilverFlying : MonoBehaviour
{
	private bool pickedUp;

	private Transform target;

	private float speed;

	private Vector3 randomDir;

	private float rndSpeed;

	private float rndMaxSpeed = 40f;

	private float rndTime;

	public void Set(Vector3 pos)
	{
		base.gameObject.SetActive(true);
		base.transform.position = pos;
		speed = -20f;
		target = MyPlayer.Instance.transform;
		pickedUp = false;
		randomDir = (UnityEngine.Random.insideUnitSphere + Vector3.up).normalized;
		rndSpeed = rndMaxSpeed;
		rndTime = 0f;
	}

	private void Update()
	{
		if (target == null)
		{
			return;
		}
		base.transform.position += (target.position - base.transform.position).normalized * MyTime.deltaTime * speed;
		if (speed < 49f)
		{
			speed = Mathf.Lerp(speed, 50f, MyTime.deltaTime * 2f);
		}
		if (rndTime < 1f)
		{
			rndTime += Time.deltaTime;
			float t = Easing.OutCirc(rndTime);
			rndSpeed = Mathf.Lerp(rndMaxSpeed, 0f, t);
			base.transform.position += randomDir * MyTime.deltaTime * rndSpeed;
		}
	}

	private void FixedUpdate()
	{
		if (!pickedUp && (target.position - base.transform.position).sqrMagnitude < 0.5f)
		{
			Pickup();
		}
	}

	private void Pickup()
	{
		AudioManager.Instance.PlaySilver();
		MyPlayer.Instance.inventory.AddSilver(1);
		PoolManager.Instance.silverPool.Release(base.gameObject);
		base.gameObject.SetActive(false);
	}
}
