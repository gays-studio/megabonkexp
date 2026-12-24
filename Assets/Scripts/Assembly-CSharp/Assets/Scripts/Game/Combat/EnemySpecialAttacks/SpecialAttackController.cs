using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks
{
	public class SpecialAttackController
	{
		private static bool enabled;

		private HashSet<EnemySpecialAttack> attacks;

		private Dictionary<EnemySpecialAttack, float> cooldowns;

		private float updateRate;

		private float nextCheckTime;

		private Enemy enemy;

		private bool isAttacking;

		private float attackOverAtTime;

		private EnemySpecialAttack currentAttack;

		public SpecialAttackController(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x22C4AAA) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		public void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22C4DD3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void UseSpecialAttack(EnemySpecialAttack attack)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C53C8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void FinishAttack()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C5343) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
