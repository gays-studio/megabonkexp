using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks
{
	[Serializable]
	public class EnemySpecialAttack : IComparer<EnemySpecialAttack>
	{
		public bool isEnabled;

		public int priority;

		public string attackName;

		public GameObject attackPrefab;

		[Header("Attack Settings")]
		public float attackChargeTime;

		public float attackRadius;

		public float attackCooldown;

		public float attackCooldownMax;

		public float initialCooldown;

		public float duration;

		public float nextSpecialAttackCooldown;

		public float triggerDistance;

		public float endLag;

		public float damageMultiplier;

		public float GetDamage(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C48B3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public int Compare(EnemySpecialAttack x, EnemySpecialAttack y)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C4909) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public EnemySpecialAttack()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C49B0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
