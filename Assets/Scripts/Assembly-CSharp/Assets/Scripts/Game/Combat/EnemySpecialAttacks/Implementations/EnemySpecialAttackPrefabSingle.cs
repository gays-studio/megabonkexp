using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using UnityEngine;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations
{
	public class EnemySpecialAttackPrefabSingle : EnemySpecialAttackPrefab
	{
		public bool grounded;

		public bool predictive;

		protected override void Init()
		{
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
		}

		private void SpawnHitEffect()
		{
			GameObject effectPrefab = GetEffectPrefab();
			if (effectPrefab != null)
			{
				effectPrefab.transform.position = base.transform.position;
				effectPrefab.SetActive(value: true);
				effectPrefab.transform.localScale = Vector3.one * base.specialAttack.attackRadius;
			}
			float attackRadius = base.specialAttack.attackRadius;
			if (Physics.CheckSphere(base.transform.position, attackRadius, GameManager.Instance.whatIsPlayer))
			{
				float damage = base.specialAttack.GetDamage(enemy);
				MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 25f, Vector3.up, ignoreShield: false, "Enemy", GetDamageFlags());
				if (eAttack == EEnemyAttack.PoisonSpikes)
				{
					MyPlayer.Instance.inventory.statusEffects.PoisonPlayer(8f);
				}
			}
			Invoke("ReturnToPool", 2f);
		}
	}
}
