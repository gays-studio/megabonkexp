using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using UnityEngine;

public class ProjectileMelee : ProjectileBase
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

	public Vector3 colliderOffset = new Vector3(0f, 0f, 0.5f);

	public float testMultiplier = 1f;

	private float forwardOffset;

	private float upOffset;

	private List<MeleeHit> effectHits = new List<MeleeHit>();

	private bool useAudio = true;

	protected override bool TryInit(int projectileIndex)
	{
		forwardOffset = weaponBase.weaponData.spawnOffset.z * WeaponUtility.GetAttackSizeMultiplier(weaponBase);
		base.transform.position = MyPlayer.Instance.transform.position + MyPlayer.Instance.playerRenderer.transform.forward * forwardOffset + Vector3.up * weaponBase.weaponData.spawnOffset.y;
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
		base.transform.position = MyPlayer.Instance.transform.position + MyPlayer.Instance.playerRenderer.transform.forward * forwardOffset + Vector3.up * weaponBase.weaponData.spawnOffset.y;
		base.transform.rotation = MyPlayer.Instance.playerRenderer.transform.rotation;
	}

	protected override void FindMovementDirection()
	{
	}

	public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = null)
	{
		int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, radius, out Collider[] buffer);
		bool flag = hitEffect == null;
		effectHits = new List<MeleeHit>();
		for (int i = 0; i < enemiesInRadiusSafe; i++)
		{
			if (EnemyManager.Instance.GetEnemy(buffer[i], out Enemy enemy))
			{
				Vector3 normalized = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
				DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, normalized);
				enemy.DamageFromPlayerWeapon(damageContainer);
				effectHits.Add(new MeleeHit(buffer[i].ClosestPoint(base.transform.position), damageContainer.direction));
				if (!flag)
				{
					Invoke("SpawnEffect", 0.1f);
					flag = true;
				}
			}
		}
	}

	private void SpawnEffect()
	{
		foreach (MeleeHit effectHit in effectHits)
		{
			weaponAttack.ProjectileHit(effectHit.pos, effectHit.dir, hitEnemy: true, useAudio);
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
}
