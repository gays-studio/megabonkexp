using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using UnityEngine;

public class Pickup : MonoBehaviour
{
	public LinkedListNode<Pickup> linkedListNode;

	public EPickup ePickup;

	private int value = 1;

	private bool pickedUp;

	private Transform target;

	private float speed;

	public Collider collider;

	public Action<int> A_ValueUpdated;

	public static Action<Pickup> A_PickupTriggered;

	private Vector3 startPosition;

	private float readyForPickupTime;

	private bool ignoreMagnetMultiplier;

	public float floatOffset = 0.4f;

	public float floatSpeed = 0.25f;

	private float floatRandomOffset;

	public float floatRotationSpeed = 100f;

	public bool animateRotation;

	public bool animatePosition;

	private void OnEnable()
	{
		A_ValueUpdated?.Invoke(value);
		pickedUp = false;
		target = null;
		speed = 0f;
		startPosition = base.transform.position;
		collider.enabled = true;
	}

	public void Set(Vector3 pos, int value, float pickupDelay)
	{
		SetValue(value);
		base.transform.position = pos;
		startPosition = pos;
		readyForPickupTime = MyTime.time + pickupDelay;
		ignoreMagnetMultiplier = ePickup != EPickup.Xp && ePickup != EPickup.Gold;
	}

	private void Awake()
	{
		floatRandomOffset = UnityEngine.Random.Range(0f, 100f);
	}

	public void AddValue(int addValue)
	{
		SetValue(value + addValue);
	}

	public void AddValue(Pickup other)
	{
		SetValue(value + other.value);
	}

	private void SetValue(int v)
	{
		value = v;
		A_ValueUpdated?.Invoke(v);
	}

	private void OnTriggerStay(Collider other)
	{
		if (CanPickup() && !(readyForPickupTime > MyTime.time) && other.gameObject.CompareTag("Player") && (!ignoreMagnetMultiplier || !((other.transform.position - base.transform.position).sqrMagnitude > 16f)))
		{
			StartFollowingPlayer(other.transform);
		}
	}

	public void StartFollowingPlayer(Transform target)
	{
		this.target = target;
		pickedUp = true;
		float num = -20f;
		if (ePickup == EPickup.Xp && MyPlayer.Instance.inventory.itemInventory.items.ContainsKey(EItem.ShatteredWisdom))
		{
			num *= 1f + (float)MyPlayer.Instance.inventory.itemInventory.GetAmount(EItem.ShatteredWisdom) * 3f;
		}
		speed = num;
		collider.enabled = false;
	}

	private void ApplyPickup()
	{
		switch (ePickup)
		{
		case EPickup.Xp:
			AudioManager.Instance.PlayXp();
			GameManager.Instance.GetPlayerInventory().AddXp(value);
			break;
		case EPickup.Magnet:
			PickupManager.Instance.PickupAllXp();
			break;
		case EPickup.Silver:
			AudioManager.Instance.PlaySilver();
			MyPlayer.Instance.inventory.AddSilver(1);
			break;
		}
		ShowUi(ePickup);
		A_PickupTriggered?.Invoke(this);
		PickupManager.Instance.PickupTriggered(this);
	}

	private void ShowUi(EPickup ePickup)
	{
		if (ePickup == EPickup.Nuke || ePickup == EPickup.Time || ePickup == EPickup.Shield || ePickup == EPickup.Rage || ePickup == EPickup.Haste || ePickup == EPickup.Stonks || ePickup == EPickup.Magnet)
		{
			string localizedString = LocalizationUtility.GetLocalizedString("Game_ScoreUi", ePickup.ToString().ToUpper() + "_NAME");
			string localizedString2 = LocalizationUtility.GetLocalizedString("Game_ScoreUi", ePickup.ToString().ToUpper() + "_DESC");
			UiManager.Instance.scoreUi.AddScore(localizedString2, localizedString);
		}
	}

	private void Update()
	{
		if (animateRotation)
		{
			base.transform.rotation = Quaternion.Euler(0f, base.transform.eulerAngles.y + Time.deltaTime * floatRotationSpeed, 0f);
		}
		if (animatePosition)
		{
			float num = Mathf.PingPong((Time.time + floatRandomOffset) * floatSpeed, floatOffset) - floatOffset * 0.5f;
			base.transform.position = startPosition + Vector3.up * num;
		}
		if (pickedUp)
		{
			base.transform.position += (target.position - base.transform.position).normalized * MyTime.deltaTime * speed;
			bool flag = MyTime.finalSwarmTimer > 10f;
			float num2 = (flag ? 150f : 50f);
			if (speed < num2 - 1f)
			{
				float num3 = (flag ? 4f : 2.5f);
				speed = Mathf.Lerp(speed, num2, MyTime.deltaTime * num3);
			}
		}
	}

	private void FixedUpdate()
	{
		if (pickedUp)
		{
			float num = ((speed > 50f) ? 1f : 0.25f);
			if ((target.position - base.transform.position).sqrMagnitude < num)
			{
				ApplyPickup();
			}
		}
	}

	public virtual bool CanPickup()
	{
		if (pickedUp)
		{
			return false;
		}
		if (ePickup == EPickup.Health && !GameManager.Instance.GetPlayerInventory().playerHealth.CanHeal())
		{
			return false;
		}
		return true;
	}

	public int GetValue()
	{
		return value;
	}
}
