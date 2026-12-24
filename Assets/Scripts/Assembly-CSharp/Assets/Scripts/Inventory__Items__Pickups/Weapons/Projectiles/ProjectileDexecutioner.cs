using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Managers;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles
{
	public class ProjectileDexecutioner : ProjectileBase
	{
		private struct MeleeHit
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

		public float projectileDistance = 5f;

		private float forwardOffset;

		private float upOffset;

		public Vector3 attackDir = Vector3.forward;

		public float executionChance = 0.1f;

		private static readonly RaycastHit[] sphereHits;

		private DamageContainer dcExecute = new DamageContainer(0f, string.Empty);

		private List<MeleeHit> effectHits = new List<MeleeHit>();

		private bool useAudio = true;

		protected override bool TryInit(int projectileIndex)
		{
			forwardOffset = weaponBase.weaponData.spawnOffset.z * WeaponUtility.GetAttackSizeMultiplier(weaponBase);
			float range = forwardOffset + projectileDistance;
			Enemy enemy = EnemyTargeting.GetEnemy(base.transform.position, range, projectileIndex, weaponBase.weaponData.useVision, null);
			attackDir = MyPlayer.Instance.playerRenderer.transform.forward;
			if (enemy != null)
			{
				attackDir = (enemy.GetFeetPosition() + Vector3.up * (MyPlayer.Instance.height * 0.5f) - MyPlayer.Instance.transform.position).normalized;
			}
			base.transform.position = MyPlayer.Instance.transform.position + attackDir * forwardOffset + Vector3.up * weaponBase.weaponData.spawnOffset.y;
			base.transform.rotation = Quaternion.LookRotation(attackDir);
			CheckZone(weaponBase, projectileRadius, weaponAttack.prefabHit);
			useAudio = true;
			return true;
		}

		protected override Vector3 GetMovementDirection()
		{
			return attackDir;
		}

		protected override void MyFixedUpdate()
		{
		}

		protected override void MyUpdate()
		{
			base.transform.position = MyPlayer.Instance.transform.position + attackDir * forwardOffset + Vector3.up * weaponBase.weaponData.spawnOffset.y;
		}

		protected override void FindMovementDirection()
		{
		}

		public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = null)
		{
			float attackSizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(weaponBase);
			Vector3 origin = base.transform.position + base.transform.forward * colliderOffset.z * attackSizeMultiplier - base.transform.forward * (radius * 2f);
			effectHits.Clear();
			bool flag = hitEffect == null;
			int num = Physics.SphereCastNonAlloc(origin, radius, base.transform.forward, sphereHits, projectileDistance * attackSizeMultiplier, GameManager.Instance.whatIsEnemy, QueryTriggerInteraction.Collide);
			for (int i = 0; i < num; i++)
			{
				RaycastHit raycastHit = sphereHits[i];
				if (!EnemyManager.Instance.GetEnemy(raycastHit.collider, out Enemy enemy))
				{
					continue;
				}
				Vector3 dir = base.transform.forward;
				if (MyRandom.random.NextDouble() < (double)executionChance)
				{
					dcExecute.Reuse(0f, weaponBase.weaponData.damageSourceName);
					dcExecute.enemy = enemy;
					DamageUtility.ApplyExecute(dcExecute);
					enemy.DamageFromPlayerWeapon(dcExecute);
				}
				else
				{
					Vector3 normalized = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
					DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, this, enemy, normalized);
					enemy.DamageFromPlayerWeapon(damageContainer);
					dir = damageContainer.direction;
				}
				if (effectHits.Count < 10)
				{
					Vector3 pos = raycastHit.collider.ClosestPoint(base.transform.position);
					effectHits.Add(new MeleeHit(pos, dir));
				}
				if (!flag)
				{
					Invoke("SpawnEffect", 0.1f);
					flag = true;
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

		public ProjectileDexecutioner()
		{
		}

		static ProjectileDexecutioner()
		{
			sphereHits = new RaycastHit[EnemyManager.maxNumEnemiesPooled];
		}
	}
}
