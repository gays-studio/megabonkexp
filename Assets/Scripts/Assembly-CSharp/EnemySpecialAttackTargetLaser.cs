using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Utility;

public class EnemySpecialAttackTargetLaser : EnemySpecialAttackPrefab
{
	public Transform laser;

	public Transform laserEnd;

	private float speed;

	private float defaultMaxSpeed = 35f;

	private float maxSpeed = 35f;

	public Transform blackhole;

	private float maxLaserLength = 999f;

	private float laserLength;

	private float overAtTime;

	private float timeToMaxSpeed = 5f;

	private float speedTimer;

	private float damageCooldown = 0.1f;

	private float nextDamageReadyTime;

	protected override void Init()
	{
		maxSpeed = defaultMaxSpeed;
		if (MapController.GetStageIndex() == 1)
		{
			maxSpeed *= 1.5f;
		}
		if (MapController.GetStageIndex() >= 2)
		{
			maxSpeed *= 2f;
		}
		speedTimer = 0f;
		speed = 0f;
		laser.transform.position = GetLaserPosition();
		Vector3 normalized = (MyPlayer.Instance.transform.position - enemy.GetCenterPosition()).normalized;
		float num = Vector3.Distance(MyPlayer.Instance.transform.position, enemy.GetCenterPosition());
		Vector3 worldPosition = RaycastUtility.RayToGround(enemy.GetCenterPosition() + normalized * num * 0.5f + Vector3.up * 500f);
		laser.LookAt(worldPosition);
		overAtTime = MyTime.time + base.specialAttack.duration;
		blackhole.transform.localScale = Vector3.zero;
	}

	private Vector3 GetLaserPosition()
	{
		return enemy.GetHeadPosition() + Vector3.up * enemy.GetHeight() * 0.1f;
	}

	private void Update()
	{
		blackhole.localScale = Vector3.Lerp(blackhole.localScale, Vector3.one * 10f, MyTime.deltaTime * 2f);
	}

	private void FixedUpdate()
	{
		if (MyTime.time >= overAtTime)
		{
			ReturnToPool();
			base.gameObject.SetActive(false);
			return;
		}
		base.transform.position = GetLaserPosition();
		laser.position = GetLaserPosition();
		if (speedTimer < 1f)
		{
			speedTimer = Mathf.Clamp01(speedTimer + MyTime.fixedDeltaTime / timeToMaxSpeed);
			float t = Easing.InCubic(speedTimer);
			speed = Mathf.Lerp(0f, maxSpeed, t);
			laserLength = Mathf.Lerp(0f, maxLaserLength, t);
		}
		Quaternion to = Quaternion.LookRotation(MyPlayer.Instance.transform.position - laser.position);
		laser.rotation = Quaternion.RotateTowards(laser.rotation, to, speed * MyTime.fixedDeltaTime);
		if (Physics.Raycast(laser.transform.position, laser.transform.forward, out var hitInfo, laserLength, GameManager.Instance.whatIsGroundAndObjects))
		{
			laser.transform.localScale = new Vector3(1f, 1f, hitInfo.distance);
		}
		else
		{
			laser.transform.localScale = new Vector3(1f, 1f, laserLength);
		}
		if (Physics.Raycast(laser.transform.position, laser.transform.forward, out var hitInfo2, laser.localScale.z, GameManager.Instance.whatIsPlayer))
		{
			laser.transform.localScale = new Vector3(1f, 1f, hitInfo2.distance + 0.5f);
		}
		laserEnd.position = laser.transform.position + laser.transform.forward * laser.transform.localScale.z;
	}

	private void OnTriggerStay(Collider other)
	{
		if (!(MyTime.time < nextDamageReadyTime))
		{
			nextDamageReadyTime = MyTime.time + damageCooldown;
			float damage = base.specialAttack.GetDamage(enemy);
			MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 0f, Vector3.up, ignoreShield: false, "Enemy", GetDamageFlags());
		}
	}
}
