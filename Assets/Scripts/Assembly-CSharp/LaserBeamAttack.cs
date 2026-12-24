using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class LaserBeamAttack : ConstantAttack
{
	public LineRenderer linerenderer;

	public GameObject laserStart;

	public GameObject laserEnd;

	private float radius = 0.5f;

	private Vector3 laserDir;

	private Enemy target;

	private float laserStopTime;

	private float laserStartedAtTime;

	private float laserReadyTime;

	private bool isShooting;

	private Vector3 prevStart;

	private Vector3 prevEnd;

	private Vector3 center;

	private Quaternion rotation;

	private Vector3 halfExtents;

	public AudioSource audioLoop;

	public GameObject explosionFx;

	private Dictionary<Collider, float> enemyHitCooldowns = new Dictionary<Collider, float>();

	private float hitCooldown = 0.5f;

	[Header("Whip Effect")]
	public int whipSegments = 20;

	public float whipAmplitude = 1f;

	public float whipFrequency = 2f;

	public float animateWhipTime = 1f;

	private float whipAnimationTime;

	private static readonly Collider[] sphereHits = new Collider[EnemyManager.maxNumEnemiesPooled];

	private static readonly Collider[] boxHits = new Collider[EnemyManager.maxNumEnemiesPooled];

	private float laserRadius = 0.5f;

	private new void Awake()
	{
		base.Awake();
		WeaponInventory.A_WeaponToggled = (Action<WeaponBase>)Delegate.Combine(WeaponInventory.A_WeaponToggled, new Action<WeaponBase>(OnWeaponToggled));
	}

	private new void OnDestroy()
	{
		base.OnDestroy();
		WeaponInventory.A_WeaponToggled = (Action<WeaponBase>)Delegate.Remove(WeaponInventory.A_WeaponToggled, new Action<WeaponBase>(OnWeaponToggled));
	}

	private void OnWeaponToggled(WeaponBase weaponBase)
	{
		StopLaser();
	}

	protected override void Init()
	{
		UpdateSize();
	}

	private void Update()
	{
		if (!isShooting && MyTime.time > laserReadyTime)
		{
			StartLaser();
		}
		RenderLaser();
	}

	private void StartLaser()
	{
		FindTarget();
		if (target == null)
		{
			laserReadyTime += 0.5f;
			return;
		}
		target.AddDebuff(EDebuff.Echo, null, GetDuration() * 2f);
		isShooting = true;
		linerenderer.enabled = true;
		laserStart.SetActive(value: true);
		laserEnd.SetActive(value: true);
		linerenderer.startWidth = laserRadius;
		laserStopTime = MyTime.time + GetDuration();
		laserReadyTime = laserStopTime + GetCooldown();
		laserStartedAtTime = MyTime.time;
		prevStart = GetBeamStart();
		prevEnd = GetBeamEnd();
		whipAnimationTime = 0f;
		audioLoop.Play();
	}

	private void StopLaser()
	{
		isShooting = false;
		linerenderer.enabled = false;
		laserStart.SetActive(value: false);
		laserEnd.SetActive(value: false);
		audioLoop.Stop();
		explosionFx.SetActive(value: true);
		explosionFx.transform.position = laserEnd.transform.position;
		target.RemoveDebuff(EDebuff.Echo, fromDeath: false);
		DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, null, target, (GetBeamEnd() - GetBeamStart()).normalized);
		damageContainer.damage *= GetDuration() * 3f;
		target.DamageFromPlayerWeapon(damageContainer);
	}

	private void RenderLaser()
	{
		if (!isShooting)
		{
			return;
		}
		if (target == null)
		{
			StopLaser();
		}
		Vector3 normalized = (GetBeamEnd() - GetBeamStart()).normalized;
		Vector3 vector = target.collider.ClosestPoint(target.GetCenterPosition() - normalized * 5f);
		Vector3 position = MyPlayer.Instance.playerRenderer.hips.position;
		Vector3 vector2 = vector + normalized * 0.5f;
		laserStart.transform.position = position;
		laserEnd.transform.position = vector2;
		laserStart.transform.rotation = Quaternion.LookRotation(normalized);
		whipAnimationTime = Mathf.Min(animateWhipTime, whipAnimationTime + Time.deltaTime);
		float num = whipAnimationTime / animateWhipTime;
		float num2 = Easing.OutCubic(num);
		if (whipAnimationTime >= animateWhipTime)
		{
			linerenderer.positionCount = 2;
			linerenderer.SetPosition(0, position);
			linerenderer.SetPosition(1, vector2);
		}
		else
		{
			int num3 = whipSegments + 1;
			Vector3[] array = new Vector3[num3];
			Vector3 vector3 = Vector3.Cross(normalized, Vector3.up).normalized;
			if (vector3.sqrMagnitude < 0.01f)
			{
				vector3 = Vector3.Cross(normalized, Vector3.right);
			}
			float num4 = Mathf.Lerp(whipAmplitude, 0f, num);
			Vector3 b = Vector3.Lerp(position, vector2, Mathf.Max(0f, Mathf.Clamp01(num2 * 2f)));
			for (int i = 0; i < num3; i++)
			{
				float num5 = (float)i / (float)whipSegments;
				float num6 = Mathf.Sin(num5 * whipFrequency * Mathf.PI * 2f - num2 * Mathf.PI * 2f) * num4 * Mathf.Lerp(1f, num5, num2);
				array[i] = Vector3.Lerp(position, b, num5) + vector3 * num6;
			}
			linerenderer.positionCount = num3;
			linerenderer.SetPositions(array);
		}
		float t = Mathf.Clamp01((MyTime.time - laserStartedAtTime) / (laserStopTime - laserStartedAtTime));
		float t2 = Easing.InPower(t, 6);
		audioLoop.pitch = Mathf.Lerp(1f, 2f, t2);
	}

	private Vector3 GetBeamStart()
	{
		return MyPlayer.Instance.playerRenderer.hips.position;
	}

	private Vector3 GetBeamEnd()
	{
		if (target == null)
		{
			return GetBeamStart();
		}
		return target.GetCenterPosition();
	}

	private void FindTarget()
	{
		target = EnemyTargeting.GetEnemy(base.transform.position, WeaponUtility.GetWeaponRange(weaponBase), 0, weaponBase.weaponData.useVision, null);
	}

	private void FixedUpdate()
	{
		if (!isShooting)
		{
			return;
		}
		if (MyTime.time > laserStopTime)
		{
			StopLaser();
			return;
		}
		Vector3 beamStart = GetBeamStart();
		Vector3 beamEnd = GetBeamEnd();
		Vector3 vector = beamEnd - prevStart;
		float magnitude = vector.magnitude;
		if (magnitude < Mathf.Epsilon)
		{
			int count = Physics.OverlapSphereNonAlloc(beamStart, laserRadius, sphereHits, GameManager.Instance.whatIsEnemy);
			ProcessHits(sphereHits, count);
		}
		else
		{
			halfExtents = new Vector3(laserRadius, laserRadius, magnitude * 0.5f + laserRadius);
			center = prevStart + vector * 0.5f;
			rotation = Quaternion.LookRotation(vector.normalized, Vector3.up);
			int count2 = Physics.OverlapBoxNonAlloc(center, halfExtents, boxHits, rotation, GameManager.Instance.whatIsEnemy);
			ProcessHits(boxHits, count2);
		}
		prevStart = beamStart;
		prevEnd = beamEnd;
	}

	private void ProcessHits(Collider[] colliders, int count)
	{
		for (int i = 0; i < count; i++)
		{
			HitEnemy(colliders[i]);
		}
	}

	private void HitEnemy(Collider collider)
	{
		if (!(collider == target.collider) && (!enemyHitCooldowns.TryGetValue(collider, out var value) || !(MyTime.time - value < hitCooldown)) && EnemyManager.Instance.GetEnemy(collider, out var enemy) && !enemy.IsDead())
		{
			Vector3 normalized = (prevEnd - prevStart).normalized;
			DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, null, enemy, normalized);
			enemy.DamageFromPlayerWeapon(damageContainer);
			Vector3 vector = collider.ClosestPoint(enemy.GetCenterPosition() - normalized * 5f);
			EffectManager.Instance.EnemyHitEffect(vector + normalized * 0.5f, normalized, enemy, weaponBase.weaponData.eWeapon, null, useSfx: true);
			enemyHitCooldowns[collider] = MyTime.time;
		}
	}

	private void UpdateSize()
	{
		laserRadius = radius * WeaponUtility.GetAttackSizeMultiplier(weaponBase);
		linerenderer.startWidth = laserRadius;
	}

	private float GetRadius()
	{
		return laserRadius;
	}

	public override float GetAuraRotationSpeed()
	{
		return 0f;
	}

	private float GetDuration()
	{
		return WeaponUtility.GetDuration(weaponBase);
	}

	private float GetCooldown()
	{
		return WeaponUtility.GetWeaponCooldown(weaponBase) + 1f;
	}

	protected override void OnWeaponStatUpdate(EStat stat, EWeapon weapon)
	{
		if (weaponBase.weaponData.eWeapon == weapon)
		{
			OnStatUpdate(stat);
		}
	}

	protected override void OnStatUpdate(EStat stat)
	{
		if (stat == EStat.SizeMultiplier)
		{
			UpdateSize();
		}
	}
}
