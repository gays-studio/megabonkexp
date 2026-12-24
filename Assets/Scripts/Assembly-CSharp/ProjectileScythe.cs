using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;

public class ProjectileScythe : ProjectileBase
{
	public class MeleeHit
	{
		public Vector3 pos;

		public Vector3 dir;

		public MeleeHit(Vector3 pos, Vector3 dir)
		{
			this.pos = pos;
			this.dir = dir;
		}
	}

	public Vector3 colliderOffset;

	public float testMultiplier;

	private float upOffset;

	private float bigHitMultiplierSize;

	private float bigHitMultiplierDamage;

	private bool isThisHitBig;

	public ParticleSystem ps;

	private ParticleSystem.MainModule main;

	public Color defaultColor;

	public Color bigHitColor;

	public static bool nextHitIsBig;

	private static float nextBigHitReadyTime;

	private float bigHitCooldown;

	private List<MeleeHit> effectHits;

	private bool useAudio;

	protected override bool TryInit(int projectileIndex)
	{
		main = ps.main;
		isThisHitBig = false;
		if (nextHitIsBig)
		{
			nextHitIsBig = false;
			isThisHitBig = true;
			projectileRadius *= bigHitMultiplierSize;
			base.transform.localScale *= bigHitMultiplierSize;
			bigHitColor.a = main.startColor.color.a;
			main.startColor = bigHitColor;
		}
		else
		{
			defaultColor.a = main.startColor.color.a;
			main.startColor = defaultColor;
		}
		base.transform.position = MyPlayer.Instance.transform.position + MyPlayer.Instance.playerRenderer.transform.forward + Vector3.up * weaponBase.weaponData.spawnOffset.y;
		base.transform.rotation = MyPlayer.Instance.playerRenderer.transform.rotation;
		CheckZone(weaponBase, projectileRadius, weaponAttack.prefabHit);
		useAudio = true;
		return true;
	}

	protected override Vector3 GetMovementDirection()
	{
		return base.transform.forward;
	}

	protected override void MyFixedUpdate()
	{
	}

	protected override void MyUpdate()
	{
		base.transform.position = MyPlayer.Instance.transform.position + MyPlayer.Instance.playerRenderer.transform.forward + Vector3.up * weaponBase.weaponData.spawnOffset.y;
		base.transform.rotation = MyPlayer.Instance.playerRenderer.transform.rotation;
	}

	protected override void FindMovementDirection()
	{
	}

	public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = null)
	{
		_ = base.transform.right;
		_ = base.transform.up;
		_ = base.transform.forward;
		WeaponUtility.GetAttackSizeMultiplier(weaponBase);
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, radius, out var buffer);
		bool flag = hitEffect == null;
		effectHits = new List<MeleeHit>();
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			if (!EnemyManager.Instance.GetEnemy(buffer[i], out var enemy))
			{
				continue;
			}
			Vector3 normalized = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
			DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, normalized);
			if (isThisHitBig)
			{
				damageContainer.damage *= bigHitMultiplierDamage;
			}
			enemy.DamageFromPlayerWeapon(damageContainer);
			effectHits.Add(new MeleeHit(buffer[i].ClosestPoint(base.transform.position), damageContainer.direction));
			if (!flag)
			{
				Invoke("SpawnEffect", 0.1f);
				flag = true;
			}
			if (!nextHitIsBig && enemy.IsDead() && enemy.IsElite() && MyTime.time >= nextBigHitReadyTime)
			{
				nextHitIsBig = true;
				nextBigHitReadyTime = MyTime.time + bigHitCooldown;
			}
		}
	}

	private void SpawnEffect()
	{
		foreach (MeleeHit effectHit in effectHits)
		{
			weaponAttack.ProjectileHit(effectHit.pos, effectHit.dir, true, useAudio);
			useAudio = false;
		}
	}

	private float GetRadius()
	{
		return projectileRadius;
	}

	protected override bool CheckCollision(Collider collider, Vector3 normal)
	{
		return false;
	}

	protected override void StepMovement()
	{
	}

	protected override void CheckSpawnCollision()
	{
	}

	public ProjectileScythe()
	{
		colliderOffset = new Vector3(0f, 0f, 0.5f);
		testMultiplier = 1f;
		bigHitMultiplierSize = 1.5f;
		bigHitMultiplierDamage = 2f;
		bigHitCooldown = 2f;
		effectHits = new List<MeleeHit>();
		useAudio = true;
	}
}
