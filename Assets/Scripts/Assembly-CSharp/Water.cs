using System;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Utility;
using UnityEngine;

public class Water : MonoBehaviour
{
	public MeshRenderer waterUpper;

	public MeshRenderer waterUnder;

	private bool isCameraUnder;

	private bool isPlayerUnder;

	private bool isDamageZone;

	private MapData mapData;

	private StageData stageData;

	public static Action<Water> A_CameraEnterWater;

	public static Action<Water> A_CameraExitWater;

	public static Action<Water> A_PlayerEnterWater;

	public static Action<Water> A_PlayerExitWater;

	private GameObject splashFx;

	public GameObject lavaSplashFx;

	public Material lavaMaterial;

	private float nextDamageTime;

	private float damageInterval;

	private float damage;

	private float threshold;

	private float nextSplashTime;

	private float splashInterval;

	public Color color { get; private set; }

	public void Set(MapData mapData, StageData stageData)
	{
		this.mapData = mapData;
		this.stageData = stageData;
		if (!(stageData.waterMaterial == null))
		{
			waterUpper.material = stageData.waterMaterial;
			waterUnder.material = stageData.waterMaterial;
			color = stageData.waterMaterial.GetColor("_MidColor");
			isDamageZone = mapData.isWaterDamaging;
			splashFx = stageData.waterSplashFx;
		}
	}

	public void SetFloorIsLava()
	{
		splashFx = lavaSplashFx;
		isDamageZone = true;
		waterUpper.material = lavaMaterial;
		waterUnder.material = lavaMaterial;
		color = lavaMaterial.GetColor("_MidColor");
	}

	private void FixedUpdate()
	{
		if (isDamageZone && isPlayerUnder && !(nextDamageTime > MyTime.time))
		{
			damage *= 1.1f;
			MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 0f, Vector3.zero, ignoreShield: false, "Drowning", DcFlags.BypassAll | DcFlags.BossDamage);
			nextDamageTime = MyTime.time + damageInterval;
		}
	}

	private void Update()
	{
		if (PlayerCamera.Instance == null)
		{
			return;
		}
		if (!isCameraUnder && PlayerCamera.Instance.transform.position.y < base.transform.position.y)
		{
			isCameraUnder = true;
			A_CameraEnterWater?.Invoke(this);
		}
		else if (isCameraUnder && PlayerCamera.Instance.transform.position.y > base.transform.position.y)
		{
			isCameraUnder = false;
			A_CameraExitWater?.Invoke(this);
		}
		if (!isPlayerUnder && MyPlayer.Instance.GetFeetPosition().y < base.transform.position.y - threshold)
		{
			if (MyTime.time > nextDamageTime + 4f)
			{
				damage = Mathf.FloorToInt(Mathf.Clamp((float)MyPlayer.Instance.inventory.playerHealth.maxHp * 0.005f - 1f, 0f, PlayerHealth.maxMaxHp) + 1f);
			}
			isPlayerUnder = true;
			if (MyTime.time > nextSplashTime && MyPlayer.Instance.playerMovement.GetFallSpeed() < -1f && splashFx != null)
			{
				UnityEngine.Object.Instantiate(splashFx, MyPlayer.Instance.GetFeetPosition(), Quaternion.identity);
				nextSplashTime = MyTime.time + splashInterval;
			}
			A_PlayerEnterWater?.Invoke(this);
		}
		else if (isPlayerUnder && MyPlayer.Instance.GetFeetPosition().y > base.transform.position.y - threshold)
		{
			isPlayerUnder = false;
			A_PlayerExitWater?.Invoke(this);
			if (MyTime.time > nextSplashTime && MyPlayer.Instance.playerMovement.GetFallSpeed() > 1f && splashFx != null)
			{
				UnityEngine.Object.Instantiate(splashFx, MyPlayer.Instance.GetFeetPosition(), Quaternion.identity);
				nextSplashTime = MyTime.time + splashInterval;
			}
		}
	}

	public Water()
	{
		damageInterval = 1f;
		damage = 1f;
		threshold = 0.15f;
		splashInterval = 1f;
	}
}
