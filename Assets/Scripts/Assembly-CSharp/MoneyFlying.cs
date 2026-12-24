using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class MoneyFlying : MonoBehaviour
{
	public static int maxMoneyObjects = 30;

	public int value = 1;

	private bool pickedUp;

	private Transform target;

	private float speed;

	public ParticleSystem ps;

	public Color colorTier1;

	public Color colorTier2;

	public Color colorTier3;

	private float currentSize;

	private Vector3 randomDir;

	private float rndSpeed;

	private float rndMaxSpeed = 40f;

	private float rndTime;

	private Vector3 lastPosition;

	public void Set(int value, Vector3 pos)
	{
		base.gameObject.SetActive(value: true);
		base.transform.position = pos;
		lastPosition = pos;
		this.value = value;
		pickedUp = false;
		speed = -20f;
		target = MyPlayer.Instance.transform;
		randomDir = (UnityEngine.Random.insideUnitSphere + Vector3.up).normalized;
		rndSpeed = rndMaxSpeed;
		rndTime = 0f;
		RefreshVisuals();
	}

	public void AddValue(int value)
	{
		this.value += value;
		RefreshVisuals();
	}

	private void RefreshVisuals()
	{
		Color startColor = colorTier1;
		float num = 0.4f;
		if (value >= MoneyUtility.moneyTiers[0])
		{
			startColor = colorTier3;
			num = 1f;
		}
		else if (value >= MoneyUtility.moneyTiers[1])
		{
			startColor = colorTier2;
			num = 0.8f;
		}
		if (num != currentSize)
		{
			ps.startColor = startColor;
			ps.transform.localScale = Vector3.one * num;
			currentSize = num;
		}
	}

	private void Update()
	{
		lastPosition = base.transform.position;
		Vector3 normalized = (target.position - base.transform.position).normalized;
		base.transform.position += normalized * MyTime.deltaTime * speed;
		bool flag = MyTime.finalSwarmTimer > 10f;
		float num = (flag ? 150f : 50f);
		if (speed < num)
		{
			speed = Mathf.Lerp(speed, num, MyTime.deltaTime * (flag ? 4f : 2f));
		}
		if (rndTime < 1f)
		{
			rndTime += Time.deltaTime;
			rndSpeed = Mathf.Lerp(rndMaxSpeed, 0f, Easing.OutCirc(rndTime));
			base.transform.position += randomDir * MyTime.deltaTime * rndSpeed;
		}
	}

	private void FixedUpdate()
	{
		if (!pickedUp)
		{
			float num = ((MyTime.finalSwarmTimer > 10f) ? 2f : 0.25f);
			if (DistancePointToSegment(target.position, lastPosition, base.transform.position) <= num)
			{
				Pickup();
			}
		}
	}

	private float DistancePointToSegment(Vector3 p, Vector3 a, Vector3 b)
	{
		Vector3 vector = b - a;
		Vector3 lhs = p - a;
		float num = Mathf.Clamp01(Vector3.Dot(lhs, vector) / vector.sqrMagnitude);
		Vector3 b2 = a + vector * num;
		return Vector3.Distance(p, b2);
	}

	private void Pickup()
	{
		AudioManager.Instance.PlayGold();
		GameManager.Instance.GetPlayerInventory().ChangeGold(value);
		base.gameObject.SetActive(value: false);
		PoolManager.Instance.goldPool.Release(base.gameObject);
	}
}
