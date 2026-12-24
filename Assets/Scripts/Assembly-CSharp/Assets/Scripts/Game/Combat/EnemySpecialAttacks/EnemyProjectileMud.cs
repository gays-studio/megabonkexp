using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Game.Spawning;
using UnityEngine;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks
{
	public class EnemyProjectileMud : EnemySpecialAttackPrefab
	{
		public GameObject hitEffect;

		public ParticleSystem mudParticles;

		public Transform slamParticles;

		public Transform preParticles;

		public bool grounded;

		public bool predictive;

		protected override void Init()
		{
			hitEffect.SetActive(value: false);
			preParticles.gameObject.SetActive(value: true);
			Vector3 vector = MyPlayer.Instance.transform.position;
			if (predictive)
			{
				vector += MyPlayer.Instance.playerMovement.GetVelocity() * base.specialAttack.attackChargeTime;
			}
			if (grounded)
			{
				RaycastHit[] array = Physics.RaycastAll(vector + Vector3.up * 99f, Vector3.down, 999f, GameManager.Instance.whatIsGround);
				if (array.Length != 0)
				{
					vector = SpawnPositions.FindHitClosestToPlayerY(array, out var _).point;
				}
			}
			CreateWarningSphere(vector, SpawnHitEffect);
			base.transform.position = vector;
			slamParticles.transform.localScale = Vector3.one * base.specialAttack.attackRadius;
			preParticles.transform.localScale = Vector3.one * base.specialAttack.attackRadius;
			ParticleSystem.ShapeModule shape = mudParticles.shape;
			shape.radius = base.specialAttack.attackRadius;
		}

		private void SpawnHitEffect()
		{
			preParticles.gameObject.SetActive(value: false);
			hitEffect.SetActive(value: true);
			float attackRadius = base.specialAttack.attackRadius;
			if (Physics.CheckSphere(base.transform.position, attackRadius, GameManager.Instance.whatIsPlayer))
			{
				float damage = base.specialAttack.GetDamage(enemy);
				Vector3 normalized = (MyPlayer.Instance.transform.position - base.transform.position).normalized;
				MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 8f, normalized, ignoreShield: false, "Enemy", DcFlags.BypassEvade | DcFlags.BossDamage);
				MyPlayer.Instance.inventory.statusEffects.SlowPlayer(3f);
			}
			Invoke("ReturnToPool", 2f);
		}
	}
}
