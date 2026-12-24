using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
using Utility;

public class ProjectileDragonsBreath : ConstantAttack
{
	public ParticleSystem ps;

	public AudioSource sfx;

	public AudioClip sfxStart;

	public AudioClip sfxLoop;

	private float defaultVolume;

	private ParticleSystem.VelocityOverLifetimeModule[] velocities;

	private ParticleSystem[] particles;

	private float startTime;

	private float stopTime;

	private float previousStopTime;

	private float stopHitboxTime;

	private Dictionary<Collider, float> enemyHitCooldowns = new Dictionary<Collider, float>();

	private float enemyHitCooldown = 0.25f;

	private float hitboxCooldown = 0.06f;

	private float nextHitboxTime;

	private bool isActive;

	private float range;

	private float duration;

	private float rotationSpeed;

	private float cooldown;

	private float minCooldown = 1f;

	private Vector3 attackDir;

	private float nextFindTargetTime;

	private float findTargetInterval = 0.25f;

	private Enemy enemyTarget;

	private float lingerTime = 0.2f;

	private float scaleTimer;

	private float scaleOverTime = 0.8f;

	private float oldRange;

	private float scale = 2f;

	private float oldScale = 2f;

	protected override void Init()
	{
		particles = ps.GetComponentsInChildren<ParticleSystem>();
		velocities = new ParticleSystem.VelocityOverLifetimeModule[particles.Length];
		for (int i = 0; i < particles.Length; i++)
		{
			velocities[i] = particles[i].velocityOverLifetime;
		}
		OnStatUpdate(EStat.SizeMultiplier);
		OnStatUpdate(EStat.AttackSpeed);
		OnStatUpdate(EStat.DurationMultiplier);
		OnStatUpdate(EStat.ProjectileSpeedMultiplier);
		startTime = MyTime.time + cooldown;
		stopTime = startTime + duration;
		defaultVolume = sfx.volume;
	}

	private void Update()
	{
		if (!MyTime.paused)
		{
			base.transform.position = MyPlayer.Instance.transform.position;
			SizeUpdate();
			UpdateSfx();
		}
	}

	private void FindClosestTarget()
	{
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, range + 5f, out var buffer);
		if (enemiesInRadiusSafe <= 0)
		{
			return;
		}
		float num = float.MaxValue;
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			float num2 = Vector3.Distance(base.transform.position, buffer[i].transform.position);
			if (num2 < num && EnemyManager.Instance.GetEnemy(buffer[i], out var enemy))
			{
				enemyTarget = enemy;
				num = num2;
			}
		}
	}

	private void FixedUpdate()
	{
		if (MyTime.time >= nextFindTargetTime)
		{
			FindClosestTarget();
		}
		StepActive();
		if (!isActive && MyTime.time >= stopHitboxTime)
		{
			return;
		}
		if (isActive)
		{
			Quaternion to = MyPlayer.Instance.playerRenderer.transform.rotation;
			if (enemyTarget != null)
			{
				to = Quaternion.LookRotation(enemyTarget.GetFeetPosition() - MyPlayer.Instance.GetFeetPosition());
				if (enemyTarget.IsDeadOrDyingNextFrame())
				{
					enemyTarget = null;
				}
			}
			else
			{
				FindClosestTarget();
			}
			base.transform.rotation = Quaternion.RotateTowards(base.transform.rotation, to, rotationSpeed * Time.fixedDeltaTime);
			attackDir = base.transform.forward;
		}
		Vector3 velocity = MyPlayer.Instance.playerMovement.GetVelocity();
		Vector3 wishDir = MyPlayer.Instance.playerMovement.GetWishDir();
		ps.startSpeed = Vector3.Project(velocity, wishDir).magnitude + 15f;
		if (!(nextHitboxTime <= MyTime.time))
		{
			return;
		}
		nextHitboxTime = MyTime.time + hitboxCooldown;
		foreach (Collider item in RaycastUtility.ConeCastNew(base.transform.position, attackDir, range, 30f))
		{
			HitEnemy(item);
		}
	}

	private bool HitEnemy(Collider collider)
	{
		if (enemyHitCooldowns.TryGetValue(collider, out var value) && MyTime.time - value < enemyHitCooldown)
		{
			return false;
		}
		if (!EnemyManager.Instance.GetEnemy(collider, out var enemy) || enemy.IsDead())
		{
			return false;
		}
		Vector3 normalized = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
		DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, null, enemy, normalized);
		enemy.DamageFromPlayerWeapon(damageContainer);
		EffectManager.Instance.EnemyHitEffect(collider.ClosestPoint(base.transform.position), normalized, enemy, weaponBase.weaponData.eWeapon, null, useSfx: true);
		enemyHitCooldowns[collider] = MyTime.time;
		return true;
	}

	private void StepActive()
	{
		if (isActive && MyTime.time >= stopTime)
		{
			isActive = false;
			ParticleSystem[] array = particles;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Stop();
			}
			previousStopTime = stopTime;
			startTime = MyTime.time + cooldown;
			stopTime = startTime + duration;
			stopHitboxTime = MyTime.time + lingerTime;
		}
		else if (!isActive && MyTime.time > startTime)
		{
			isActive = true;
			ParticleSystem[] array = particles;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Play();
			}
			sfx.clip = sfxStart;
			sfx.loop = false;
			sfx.volume = defaultVolume;
			sfx.Play();
			base.transform.rotation = MyPlayer.Instance.playerRenderer.transform.rotation;
		}
	}

	private bool IsAttacking()
	{
		return isActive;
	}

	private void SizeUpdate()
	{
		if (scaleTimer < 1f)
		{
			scaleTimer = Mathf.Min(1f, scaleTimer + MyTime.deltaTime / scaleOverTime);
			float t = Easing.InOutCirc(scaleTimer);
			float num = Mathf.Lerp(oldScale, scale, t);
			base.transform.localScale = new Vector3(num, num, num);
		}
	}

	protected override void OnWeaponStatUpdate(EStat stat, EWeapon weapon)
	{
		if (weapon == weaponBase.weaponData.eWeapon)
		{
			OnStatUpdate(stat);
		}
	}

	protected override void OnStatUpdate(EStat stat)
	{
		switch (stat)
		{
		case EStat.SizeMultiplier:
			UpdateSize();
			break;
		case EStat.DurationMultiplier:
			duration = WeaponUtility.GetDuration(weaponBase);
			break;
		case EStat.ProjectileSpeedMultiplier:
			rotationSpeed = PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier) * 1500f;
			break;
		case EStat.AttackSpeed:
			UpdateCooldown();
			break;
		}
	}

	private void UpdateSize()
	{
		scaleTimer = 0f;
		range = WeaponUtility.GetAttackSizeMultiplier(weaponBase) * 8f;
		oldScale = scale;
		scale = WeaponUtility.GetAttackSizeMultiplier(weaponBase) * 2f;
	}

	private void UpdateCooldown()
	{
		cooldown = WeaponUtility.GetWeaponCooldown(weaponBase);
		minCooldown = weaponBase.weaponData.endCooldown * 0.5f;
		if (cooldown < minCooldown)
		{
			cooldown = minCooldown;
		}
	}

	public override bool IsManualRotation()
	{
		return true;
	}

	public override float GetAuraRotationSpeed()
	{
		return 0f;
	}

	private void UpdateSfx()
	{
		if (isActive && !sfx.isPlaying)
		{
			sfx.clip = sfxLoop;
			sfx.loop = true;
			sfx.Play();
		}
		else if (!isActive && sfx.isPlaying)
		{
			float t = Mathf.Clamp01((MyTime.time - previousStopTime) / 0.6f);
			sfx.volume = Mathf.Lerp(defaultVolume, 0f, Mathf.Max(0f, t));
			if (sfx.volume <= 0f)
			{
				sfx.Stop();
				sfx.volume = 1f;
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
	}
}
