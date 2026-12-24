using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Utility;
using UnityEngine;

public class Lava : MonoBehaviour
{
	private bool isCameraUnder;

	private bool isPlayerUnder;

	private bool isDamageZone;

	private MapData mapData;

	private StageData stageData;

	public static Action A_CameraEnterWater;

	public static Action A_CameraExitWater;

	public static Action A_PlayerEnterWater;

	public static Action A_PlayerExitWater;

	public GameObject splashFx;

	private float nextDamageTime = -99f;

	private float damageInterval = 1f;

	private float damage = 1f;

	private string damageSource = "Lava";

	private Collider collider;

	private Bounds bounds;

	private Vector3 lastPos;

	private float threshold = 0.15f;

	private float nextSplashTime;

	private float splashInterval = 1f;

	public Color color { get; private set; }

	private void Start()
	{
		collider = GetComponent<Collider>();
		lastPos = base.transform.position;
		Invoke("UpdateBounds", 0.25f);
	}

	private void UpdateBounds()
	{
		bounds = collider.bounds;
		lastPos = base.transform.position;
	}

	private void CheckBounds()
	{
		if (base.transform.position != lastPos)
		{
			UpdateBounds();
		}
	}

	private void FixedUpdate()
	{
		CheckBounds();
		if (isPlayerUnder && MyTime.time >= nextDamageTime)
		{
			damage *= 1.15f;
			MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 0f, Vector3.zero, ignoreShield: false, damageSource, DcFlags.BypassAll);
			nextDamageTime = MyTime.time + damageInterval;
		}
	}

	private void Update()
	{
		if (PlayerCamera.Instance == null)
		{
			return;
		}
		bool flag = bounds.Contains(PlayerCamera.Instance.transform.position);
		if (flag && !isCameraUnder)
		{
			isCameraUnder = true;
			A_CameraEnterWater?.Invoke();
		}
		else if (!flag && isCameraUnder)
		{
			isCameraUnder = false;
			A_CameraExitWater?.Invoke();
		}
		bool flag2 = bounds.Contains(MyPlayer.Instance.GetFeetPosition() + Vector3.up * 0.5f);
		if (flag2 && !isPlayerUnder)
		{
			if (MyTime.time > nextDamageTime + 4f)
			{
				damage = Mathf.FloorToInt(Mathf.Clamp((float)MyPlayer.Instance.inventory.playerHealth.maxHp * 0.05f, 0f, PlayerHealth.maxMaxHp) + 1f);
			}
			isPlayerUnder = true;
			if (MyTime.time > nextSplashTime && MyPlayer.Instance.playerMovement.GetFallSpeed() < -1f && splashFx != null)
			{
				UnityEngine.Object.Instantiate(splashFx, MyPlayer.Instance.GetFeetPosition(), Quaternion.identity);
				nextSplashTime = MyTime.time + splashInterval;
			}
			A_PlayerEnterWater?.Invoke();
		}
		else if (!flag2 && isPlayerUnder)
		{
			isPlayerUnder = false;
			A_PlayerExitWater?.Invoke();
			if (MyTime.time > nextSplashTime && MyPlayer.Instance.playerMovement.GetFallSpeed() > 1f && splashFx != null)
			{
				UnityEngine.Object.Instantiate(splashFx, MyPlayer.Instance.GetFeetPosition(), Quaternion.identity);
				nextSplashTime = MyTime.time + splashInterval;
			}
		}
	}
}
