using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Assets.Scripts.Managers;
using UnityEngine;

namespace Assets.Scripts.Game.Combat
{
	public class ProjectileExplosion : MonoBehaviour
	{
		private WeaponAttack weaponAttack;

		public GameObject collisionEffect;

		private Vector3 effectPos;

		private Vector3 effectDir;

		private bool useAudio = true;

		public void Set(WeaponAttack weaponAttack, float radius, Vector3 position, float defaultRadius)
		{
			base.transform.position = position;
			this.weaponAttack = weaponAttack;
			CheckZone(weaponAttack.weaponBase, radius, weaponAttack.prefabHit);
			float num = defaultRadius + (radius - defaultRadius) * 0.1f;
			base.gameObject.transform.localScale = Vector3.one * num;
			collisionEffect.transform.SetParent(null);
			collisionEffect.transform.localScale = Vector3.one * radius;
			collisionEffect.transform.SetParent(base.gameObject.transform);
		}

		public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = null)
		{
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, base.transform.position, radius, out var buffer);
			bool flag = hitEffect == null;
			float num = 0f;
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy))
				{
					Vector3 normalized = (enemy.GetCenterPosition() - MyPlayer.Instance.transform.position).normalized;
					DamageContainer damageContainer = WeaponUtility.GetDamageContainer(weaponBase, null, enemy, normalized);
					enemy.DamageFromPlayerWeapon(damageContainer);
					if (!flag)
					{
						effectPos = buffer[i].ClosestPoint(base.transform.position);
						effectDir = damageContainer.direction;
						Invoke("SpawnEffect", 0.1f + num);
						flag = true;
						num += 0.01f;
						if (num > 0.1f)
						{
							num = 0.1f;
						}
					}
				}
			}
		}

		private void SpawnEffect()
		{
			weaponAttack.ProjectileHit(effectPos, effectDir, hitEnemy: true, useAudio);
			useAudio = false;
		}
	}
}
