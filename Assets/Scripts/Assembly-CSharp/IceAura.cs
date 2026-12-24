using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class IceAura : ConstantAttack
{
	private float defaultRadius;

	public AttackMuzzle attackMuzzle;

	private float radius;

	private float cooldown;

	private float oldRadius;

	private float scaleTimer;

	private float scaleOverTime = 1f;

	private float minCooldown = 0.06f;

	public ParticleSystem psRing;

	public ParticleSystem psSmoke;

	public ParticleSystem psSnow;

	private ParticleSystem.EmissionModule emissionSmoke;

	private ParticleSystem.EmissionModule emissionSnow;

	private bool inited;

	private float nextCheckDamageTime;

	protected override void Init()
	{
		defaultRadius = base.transform.localScale.x;
		UpdateSize();
		UpdateCooldown();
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
		if (stat == EStat.AttackSpeed)
		{
			UpdateCooldown();
		}
		else if (stat == EStat.SizeMultiplier)
		{
			UpdateSize();
		}
	}

	public override float GetAuraRotationSpeed()
	{
		return 2f;
	}

	private void UpdateSize()
	{
		oldRadius = radius;
		scaleTimer = 0f;
		radius = WeaponUtility.GetAttackSizeMultiplier(weaponBase) * defaultRadius;
		base.transform.localScale = new Vector3(radius, radius, radius);
	}

	private void Update()
	{
		if (scaleTimer < 1f)
		{
			scaleTimer = Mathf.Min(1f, scaleTimer + MyTime.deltaTime / scaleOverTime);
			float t = Easing.InOutCirc(scaleTimer);
			float num = Mathf.Lerp(oldRadius, radius, t);
			base.transform.localScale = new Vector3(num, num, num);
		}
	}

	private void UpdateCooldown()
	{
		cooldown = WeaponUtility.GetWeaponCooldown(weaponBase);
		if (cooldown < minCooldown)
		{
			cooldown = minCooldown;
		}
		attackMuzzle.Set(1, cooldown);
		RefreshParticles();
	}

	private void RefreshParticles()
	{
		InitParticles();
		float num = Mathf.Clamp01((0.4f - cooldown) / 0.34f);
		float t = Mathf.Max(0f, num);
		emissionSmoke.SetBursts(new ParticleSystem.Burst[1]
		{
			new ParticleSystem.Burst(0f, (short)Mathf.RoundToInt(Mathf.Lerp(11f, 2f, t)))
		});
		emissionSnow.SetBursts(new ParticleSystem.Burst[1]
		{
			new ParticleSystem.Burst(0f, (short)Mathf.RoundToInt(Mathf.Lerp(15f, 2f, t)))
		});
	}

	private void InitParticles()
	{
		if (!inited)
		{
			emissionSmoke = psSmoke.emission;
			emissionSnow = psSnow.emission;
		}
	}

	private float GetFreezeTime()
	{
		return weaponBase.GetValue(EStat.DurationMultiplier);
	}

	private void FixedUpdate()
	{
		if (nextCheckDamageTime > MyTime.time)
		{
			return;
		}
		nextCheckDamageTime = MyTime.time + cooldown;
		attackMuzzle.Play();
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, radius, out var buffer);
		bool useSfx = true;
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy) && !enemy.IsDeadOrDyingNextFrame())
			{
				Vector3 normalized = (enemy.transform.position - base.transform.position).normalized;
				DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, null, enemy, normalized);
				enemy.DamageFromPlayerWeapon(damageContainer);
				enemy.AddDebuff(EDebuff.Freeze, damageContainer, GetFreezeTime());
				Vector3 hitPos = buffer[i].ClosestPoint(MyPlayer.Instance.transform.position);
				EffectManager.Instance.EnemyHitEffect(hitPos, normalized, (bool)enemy, weaponBase.weaponData.eWeapon, null, useSfx);
				useSfx = false;
			}
		}
	}
}
