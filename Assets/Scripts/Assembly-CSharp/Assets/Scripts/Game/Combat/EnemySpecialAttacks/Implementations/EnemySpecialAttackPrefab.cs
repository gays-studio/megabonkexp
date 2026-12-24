using System;
using System.Collections;
using Actors.Enemies;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations
{
	public abstract class EnemySpecialAttackPrefab : MonoBehaviour
	{
		public GameObject attackEffectPrefab;

		public EEnemyAttack eAttack;

		protected Enemy enemy;

		protected CircleWarning circleWarning;

		private bool isActive;

		public EnemySpecialAttack specialAttack { get; private set; }

		public void Set(EnemySpecialAttack attack, Enemy enemy)
		{
			isActive = true;
			specialAttack = attack;
			this.enemy = enemy;
			Init();
		}

		protected abstract void Init();

		protected void CreateWarningSphere(Vector3 pos, Action completeAction)
		{
			circleWarning = EffectManager.Instance.WarningSphere(pos, specialAttack.attackRadius, specialAttack.attackChargeTime, completeAction);
		}

		protected bool CreateWarningHitscan(Vector3 pos, Vector3 dir, float distance, Action completeAction)
		{
			return EffectManager.Instance.WarningTube(pos, dir, specialAttack.attackRadius, distance, specialAttack.attackChargeTime, completeAction);
		}

		protected GameObject GetEffectPrefab()
		{
			return PoolManager.Instance.GetEnemyAttackFx(this);
		}

		private void Awake()
		{
			Enemy.A_EnemyReleasedFromPool = (Action<Enemy>)Delegate.Combine(Enemy.A_EnemyReleasedFromPool, new Action<Enemy>(OnEnemyDied));
		}

		private void OnDestroy()
		{
			Enemy.A_EnemyReleasedFromPool = (Action<Enemy>)Delegate.Remove(Enemy.A_EnemyReleasedFromPool, new Action<Enemy>(OnEnemyDied));
		}

		protected virtual void OnEnemyDied(Enemy enemy)
		{
			if (enemy == this.enemy)
			{
				ReturnToPool();
			}
		}

		protected void ReturnToPool()
		{
			if (base.gameObject.activeSelf && isActive)
			{
				PoolManager.Instance.ReturnEnemyAttack(this);
				isActive = false;
			}
		}

		protected IEnumerator WaitForSecondsCustom(float time)
		{
			float timer = 0f;
			while (timer < time)
			{
				timer += MyTime.deltaTime;
				yield return null;
			}
		}

		protected DcFlags GetDamageFlags()
		{
			DcFlags dcFlags = DcFlags.BypassEvade | DcFlags.BossDamage;
			if (enemy.IsFinalBoss() || enemy.enemyData.enemyName == EEnemy.GhostKing)
			{
				dcFlags |= DcFlags.FinalBossDamage;
			}
			return dcFlags;
		}
	}
}
