using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class CombatAura : ConstantAttack
{
	private float defaultRadius;

	public ParticleSystem[] particles;

	private Color[] defaultColors;

	private float radius;

	private float cooldown;

	private float oldRadius;

	private float scaleTimer;

	private float scaleOverTime = 1f;

	private float fadeMultiplier = 0.25f;

	private float minSizeMultiplier = 1.5f;

	private float maxSizeMultiplier = 8f;

	private float minCooldown = 0.04f;

	private float nextCheckDamageTime;

	protected override void Init()
	{
		defaultColors = new Color[particles.Length];
		for (int i = 0; i < particles.Length; i++)
		{
			defaultColors[i] = particles[i].startColor;
		}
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
		base.transform.localScale = Vector3.one * radius;
	}

	private void Update()
	{
		if (scaleTimer < 1f)
		{
			scaleTimer = Mathf.Min(1f, scaleTimer + MyTime.deltaTime / scaleOverTime);
			float num = Mathf.Lerp(oldRadius, radius, Easing.InOutCirc(scaleTimer));
			base.transform.localScale = Vector3.one * num;
		}
	}

	private void UpdateCooldown()
	{
		cooldown = WeaponUtility.GetWeaponCooldown(weaponBase);
		if (cooldown < minCooldown)
		{
			cooldown = minCooldown;
		}
	}

	private void FixedUpdate()
	{
		if (!(MyTime.time >= nextCheckDamageTime))
		{
			return;
		}
		nextCheckDamageTime = MyTime.time + cooldown;
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, radius, out Collider[] buffer);
		if (enemiesInRadiusSafe <= 0)
		{
			return;
		}
		bool useSfx = true;
		int num = 0;
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			if (EnemyManager.Instance.GetEnemy(buffer[i], out Enemy enemy) && !enemy.IsDeadOrDyingNextFrame())
			{
				Vector3 normalized = (enemy.transform.position - base.transform.position).normalized;
				DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, null, enemy, normalized);
				enemy.DamageFromPlayerWeapon(damageContainer);
				if (num < 20)
				{
					Vector3 hitPos = buffer[i].ClosestPointOnBounds(MyPlayer.Instance.transform.position);
					EffectManager.Instance.EnemyHitEffect(hitPos, normalized, (bool)enemy, weaponBase.weaponData.eWeapon, null, useSfx);
					useSfx = false;
					num++;
				}
			}
		}
	}
}
