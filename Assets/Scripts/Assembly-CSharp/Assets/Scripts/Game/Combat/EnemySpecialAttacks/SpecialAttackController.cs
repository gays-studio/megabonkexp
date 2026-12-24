using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks
{
	public class SpecialAttackController
	{
		private static bool enabled = true;

		private HashSet<EnemySpecialAttack> attacks;

		private Dictionary<EnemySpecialAttack, float> cooldowns;

		private float updateRate = 1f;

		private float nextCheckTime;

		private Enemy enemy;

		private bool isAttacking;

		private float attackOverAtTime;

		private EnemySpecialAttack currentAttack;

		public SpecialAttackController(Enemy enemy)
		{
			this.enemy = enemy;
			nextCheckTime = MyTime.time + 3f + (float)(MyRandom.random.NextDouble() * (double)updateRate) + (float)MyRandom.random.NextDouble() * 5f;
			attacks = new HashSet<EnemySpecialAttack>();
			cooldowns = new Dictionary<EnemySpecialAttack, float>();
			EnemySpecialAttack[] specialAttacks = enemy.enemyData.specialAttacks;
			foreach (EnemySpecialAttack enemySpecialAttack in specialAttacks)
			{
				attacks.Add(enemySpecialAttack);
				cooldowns.Add(enemySpecialAttack, MyTime.time + enemySpecialAttack.initialCooldown);
			}
		}

		public void Tick()
		{
			if (!enabled || GameManager.Instance.IsTimeFreeze())
			{
				return;
			}
			if (isAttacking)
			{
				if (MyTime.time > attackOverAtTime)
				{
					FinishAttack();
				}
			}
			else
			{
				if (enemy.IsTeleporting() || MyTime.time < nextCheckTime || enemy.state != EEnemyState.Default)
				{
					return;
				}
				nextCheckTime = MyTime.time + updateRate;
				foreach (EnemySpecialAttack item in attacks.OrderBy((EnemySpecialAttack a) => a.priority).ThenBy((EnemySpecialAttack a) => MyRandom.random.Next()).ToList())
				{
					if ((!Application.isEditor || item.isEnabled) && !(MyTime.time < cooldowns[item]) && !(enemy.enemyMovement.distanceToTarget > item.triggerDistance))
					{
						UseSpecialAttack(item);
						break;
					}
				}
			}
		}

		private void UseSpecialAttack(EnemySpecialAttack attack)
		{
			GameObject enemyAttack = PoolManager.Instance.GetEnemyAttack(attack);
			if (enemyAttack == null)
			{
				MyLogger.LogError("Attasck prefab was null, pool is too small? Attack: " + attack.attackName);
				return;
			}
			enemyAttack.GetComponent<EnemySpecialAttackPrefab>().Set(attack, enemy);
			isAttacking = true;
			currentAttack = attack;
			enemy.StartSpecialAttack();
			attackOverAtTime = MyTime.time + attack.attackChargeTime + attack.endLag;
			float num = attack.attackCooldown;
			if (attack.attackCooldownMax > attack.attackCooldown)
			{
				num = UnityEngine.Random.Range(attack.attackCooldown, attack.attackCooldownMax);
			}
			cooldowns[attack] = MyTime.time + num;
		}

		private void FinishAttack()
		{
			isAttacking = false;
			enemy.EndSpecialAttack();
			nextCheckTime = MyTime.time + currentAttack.nextSpecialAttackCooldown;
		}
	}
}
