using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks
{
	[Serializable]
	public class EnemySpecialAttack : IComparer<EnemySpecialAttack>
	{
		public bool isEnabled = true;

		public int priority;

		public string attackName;

		public GameObject attackPrefab;

		[Header("Attack Settings")]
		public float attackChargeTime = 1f;

		public float attackRadius = 4f;

		public float attackCooldown = 5f;

		public float attackCooldownMax;

		public float initialCooldown;

		public float duration;

		public float nextSpecialAttackCooldown = 3f;

		public float triggerDistance = 5f;

		public float endLag = 1f;

		public float damageMultiplier = 1f;

		public float GetDamage(Enemy enemy)
		{
			return EnemyStats.GetDamage(enemy) * damageMultiplier;
		}

		public int Compare(EnemySpecialAttack x, EnemySpecialAttack y)
		{
			if (x == y)
			{
				return 0;
			}
			if (y == null)
			{
				return 1;
			}
			if (x == null)
			{
				return -1;
			}
			int num = x.priority.CompareTo(y.priority);
			if (num == 0)
			{
				return MyRandom.random.Next(-1, 2);
			}
			return num;
		}
	}
}
