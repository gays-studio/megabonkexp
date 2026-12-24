using System.Collections;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations
{
	public class EnemySpecialAttackFollowing : EnemySpecialAttackPrefab
	{
		public bool grounded = true;

		public bool predictive;

		public float delayBetweenHits = 0.4f;

		public int numHits = 8;

		private int numSpawned;

		protected override void Init()
		{
			numSpawned = 0;
			attackEffectPrefab.transform.localScale = Vector3.one * base.specialAttack.attackRadius;
			StartCoroutine(DoAttack());
		}

		private IEnumerator DoAttack()
		{
			for (int i = 0; i < numHits; i++)
			{
				Vector3 pos = MyPlayer.Instance.transform.position;
				if (predictive)
				{
					pos += MyPlayer.Instance.playerMovement.GetVelocity() * base.specialAttack.attackChargeTime;
				}
				if (grounded)
				{
					RaycastHit[] hits = Physics.RaycastAll(pos + Vector3.up * 99f, Vector3.down, 999f, GameManager.Instance.whatIsGround);
					pos = SpawnPositions.FindHitClosestToPlayerY(hits, out var _).point;
				}
				CreateWarningSphere(pos, delegate
				{
					SpawnHitEffect(pos);
				});
				float elapsed = 0f;
				while (elapsed < delayBetweenHits)
				{
					elapsed += MyTime.deltaTime;
					yield return null;
				}
			}
		}

		private void SpawnHitEffect(Vector3 pos)
		{
			GameObject effectPrefab = GetEffectPrefab();
			if (effectPrefab != null)
			{
				effectPrefab.transform.position = pos;
				effectPrefab.SetActive(value: true);
				effectPrefab.transform.localScale = Vector3.one * base.specialAttack.attackRadius;
			}
			float attackRadius = base.specialAttack.attackRadius;
			if (Physics.CheckSphere(pos, attackRadius, GameManager.Instance.whatIsPlayer))
			{
				float damage = base.specialAttack.GetDamage(enemy);
				MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 25f, Vector3.up, ignoreShield: false, "Enemy", GetDamageFlags());
			}
			numSpawned++;
			if (numSpawned >= numHits)
			{
				ReturnToPool();
			}
		}
	}
}
